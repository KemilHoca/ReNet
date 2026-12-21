-- =====================================================================
-- Internet Cafe Management System - Veritabanı şeması (PostgreSQL)
-- Tekrar çalıştırılabilir: var olan tablo ve indekslere dokunmaz.
-- Bütün tarihler timestamptz (UTC), bütün ücretler numeric tipindedir.
-- =====================================================================

-- Arama ve mükerrer kayıt kontrolünde Türkçe harfleri doğru küçültür.
-- (Veritabanının dil ayarından bağımsız çalışması için harfler elle eşlenir.)
CREATE OR REPLACE FUNCTION normalize_text(value text) RETURNS text
LANGUAGE sql IMMUTABLE
SET search_path = pg_catalog
AS $$
    SELECT lower(translate(trim(coalesce(value, '')), 'İIıŞÇĞÜÖ', 'iiişçğüö'));
$$;

-- Telefon numarasında yalnızca rakamları bırakır: "0532 111" -> "0532111"
CREATE OR REPLACE FUNCTION normalize_phone(value text) RETURNS text
LANGUAGE sql IMMUTABLE
SET search_path = pg_catalog
AS $$
    SELECT regexp_replace(coalesce(value, ''), '[^0-9]', '', 'g');
$$;

CREATE TABLE IF NOT EXISTS admin_users (
    id                   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username             text        NOT NULL UNIQUE,
    password_hash        text        NOT NULL,
    must_change_password boolean     NOT NULL DEFAULT true,
    created_at           timestamptz NOT NULL DEFAULT now(),
    updated_at           timestamptz NOT NULL DEFAULT now()
);

-- Tek satırlık ayar tablosu. CHECK (id = 1) ikinci satırı engeller.
CREATE TABLE IF NOT EXISTS app_settings (
    id                  integer        PRIMARY KEY DEFAULT 1 CHECK (id = 1),
    default_hourly_rate numeric(10, 2) NOT NULL DEFAULT 60 CHECK (default_hourly_rate > 0),
    updated_at          timestamptz    NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS salons (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        text        NOT NULL CHECK (length(trim(name)) > 0),
    salon_type  text        NOT NULL CHECK (length(trim(salon_type)) > 0),
    -- Salon adresi her zaman http://localhost:PORT olduğu için yalnızca port saklanır.
    port        integer     NOT NULL CHECK (port BETWEEN 1024 AND 65535),
    description text        NOT NULL DEFAULT '',
    created_at  timestamptz NOT NULL DEFAULT now(),
    deleted_at  timestamptz NULL
);

-- İki aktif salon aynı portu kullanamaz; silinen salonun portu yeniden kullanılabilir.
CREATE UNIQUE INDEX IF NOT EXISTS ux_salons_active_port ON salons (port) WHERE deleted_at IS NULL;

CREATE TABLE IF NOT EXISTS computers (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    salon_id    bigint         NOT NULL REFERENCES salons (id),
    name        text           NOT NULL CHECK (length(trim(name)) > 0),
    processor   text           NOT NULL DEFAULT '',
    ram         text           NOT NULL DEFAULT '',
    gpu         text           NOT NULL DEFAULT '',
    storage     text           NOT NULL DEFAULT '',
    location    text           NOT NULL DEFAULT '',
    hourly_rate numeric(10, 2) NOT NULL CHECK (hourly_rate > 0),
    sort_order  integer        NOT NULL DEFAULT 0,
    created_at  timestamptz    NOT NULL DEFAULT now(),
    deleted_at  timestamptz    NULL
);

CREATE INDEX IF NOT EXISTS ix_computers_salon ON computers (salon_id, sort_order) WHERE deleted_at IS NULL;

CREATE TABLE IF NOT EXISTS customers (
    id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    first_name text        NOT NULL CHECK (length(trim(first_name)) > 0),
    last_name  text        NOT NULL CHECK (length(trim(last_name)) > 0),
    phone      text        NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    deleted_at timestamptz NULL
);

-- *_name, hourly_rate ve salon_port alanları kiralama anındaki değerlerin kopyasıdır (snapshot).
-- Kaynak kayıt sonradan değişse veya silinse bile geçmiş aynı kalır.
CREATE TABLE IF NOT EXISTS rentals (
    id                bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    computer_id       bigint         NOT NULL REFERENCES computers (id),
    customer_id       bigint         NOT NULL REFERENCES customers (id),
    salon_id          bigint         NOT NULL REFERENCES salons (id),
    computer_name     text           NOT NULL,
    customer_name     text           NOT NULL,
    salon_name        text           NOT NULL,
    salon_port        integer        NOT NULL,
    hourly_rate       numeric(10, 2) NOT NULL CHECK (hourly_rate > 0),
    status            text           NOT NULL DEFAULT 'Active'
                      CHECK (status IN ('Active', 'Paused', 'AwaitingPayment', 'Completed', 'Cancelled')),
    payment_status    text           NOT NULL DEFAULT 'None'
                      CHECK (payment_status IN ('None', 'Paid', 'Debt')),
    started_at        timestamptz    NOT NULL,
    ended_at          timestamptz    NULL,
    billable_seconds  bigint         NULL CHECK (billable_seconds >= 0),
    total_amount      numeric(18, 6) NULL CHECK (total_amount >= 0),
    is_locked         boolean        NOT NULL DEFAULT false,
    last_restarted_at timestamptz    NULL,
    -- Duraklat/devam işlemlerinde artar. Eş zamanlı "sonlandır" isteğinin eski veriyle hesap yapmasını önler.
    version           integer        NOT NULL DEFAULT 1,

    CONSTRAINT ck_rentals_end_after_start CHECK (ended_at IS NULL OR ended_at >= started_at),
    CONSTRAINT ck_rentals_finished_has_totals CHECK (
        status IN ('Active', 'Paused')
        OR (ended_at IS NOT NULL AND billable_seconds IS NOT NULL AND total_amount IS NOT NULL)
    ),
    CONSTRAINT ck_rentals_completed_is_settled CHECK (
        (status = 'Completed') = (payment_status <> 'None')
    ),
    CONSTRAINT ck_rentals_cancelled_is_free CHECK (status <> 'Cancelled' OR total_amount = 0)
);

-- Bir bilgisayarda ve bir müşteride aynı anda yalnızca bir açık kiralama olabilir.
CREATE UNIQUE INDEX IF NOT EXISTS ux_rentals_open_computer ON rentals (computer_id)
    WHERE status IN ('Active', 'Paused', 'AwaitingPayment');
CREATE UNIQUE INDEX IF NOT EXISTS ux_rentals_open_customer ON rentals (customer_id)
    WHERE status IN ('Active', 'Paused', 'AwaitingPayment');
CREATE INDEX IF NOT EXISTS ix_rentals_customer ON rentals (customer_id);
CREATE INDEX IF NOT EXISTS ix_rentals_computer ON rentals (computer_id);
CREATE INDEX IF NOT EXISTS ix_rentals_ended_at ON rentals (ended_at);
CREATE INDEX IF NOT EXISTS ix_rentals_debt ON rentals (customer_id) WHERE payment_status = 'Debt';

-- Her duraklatma bir satırdır. resumed_at boşsa duraklatma hâlâ sürüyordur.
CREATE TABLE IF NOT EXISTS rental_pauses (
    id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    rental_id  bigint      NOT NULL REFERENCES rentals (id),
    paused_at  timestamptz NOT NULL,
    resumed_at timestamptz NULL,
    CHECK (resumed_at IS NULL OR resumed_at >= paused_at)
);

CREATE INDEX IF NOT EXISTS ix_rental_pauses_rental ON rental_pauses (rental_id);
CREATE UNIQUE INDEX IF NOT EXISTS ux_rental_pauses_open ON rental_pauses (rental_id) WHERE resumed_at IS NULL;

CREATE TABLE IF NOT EXISTS payments (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id   bigint         NOT NULL REFERENCES customers (id),
    customer_name text           NOT NULL,
    method        text           NOT NULL CHECK (method IN ('Cash', 'Card')),
    total_amount  numeric(18, 6) NOT NULL CHECK (total_amount >= 0),
    -- true: sonradan kapatılan borç, false: oturum sonunda alınan ödeme
    is_debt_payment boolean      NOT NULL DEFAULT false,
    paid_at       timestamptz    NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_payments_paid_at ON payments (paid_at);
CREATE INDEX IF NOT EXISTS ix_payments_customer ON payments (customer_id);

-- Bir ödeme birden fazla kiralamayı kapatabilir.
-- rental_id UNIQUE olduğu için aynı kiralama iki kez tahsil edilemez.
CREATE TABLE IF NOT EXISTS payment_allocations (
    id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    payment_id bigint         NOT NULL REFERENCES payments (id),
    rental_id  bigint         NOT NULL UNIQUE REFERENCES rentals (id),
    amount     numeric(18, 6) NOT NULL CHECK (amount >= 0)
);

CREATE INDEX IF NOT EXISTS ix_payment_allocations_payment ON payment_allocations (payment_id);

-- Supabase "public" şemasını kendi REST API'sinden de yayınlar. RLS açık ve politika tanımsız
-- olduğunda o yoldan hiçbir veri okunamaz; yalnızca Backend (tablo sahibi) erişebilir.
ALTER TABLE admin_users         ENABLE ROW LEVEL SECURITY;
ALTER TABLE app_settings        ENABLE ROW LEVEL SECURITY;
ALTER TABLE salons              ENABLE ROW LEVEL SECURITY;
ALTER TABLE computers           ENABLE ROW LEVEL SECURITY;
ALTER TABLE customers           ENABLE ROW LEVEL SECURITY;
ALTER TABLE rentals             ENABLE ROW LEVEL SECURITY;
ALTER TABLE rental_pauses       ENABLE ROW LEVEL SECURITY;
ALTER TABLE payments            ENABLE ROW LEVEL SECURITY;
ALTER TABLE payment_allocations ENABLE ROW LEVEL SECURITY;
