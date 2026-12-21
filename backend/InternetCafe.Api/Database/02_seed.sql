-- =====================================================================
-- Kurgusal örnek veriler: 3 salon, 10 bilgisayar, 3 müşteri.
-- Tekrar çalıştırılabilir: veri bulunan tabloya ekleme yapmaz.
-- Yönetici hesabını parola hash'i gerektiği için Backend ilk açılışta oluşturur.
-- =====================================================================

INSERT INTO app_settings (id, default_hourly_rate) VALUES (1, 60)
ON CONFLICT (id) DO NOTHING;

DO $$
DECLARE
    game_id  bigint;
    study_id bigint;
    vip_id   bigint;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM salons) THEN
        INSERT INTO salons (name, salon_type, port, description)
        VALUES ('Oyun Salonu', 'Oyun Salonu', 5201, 'Rekabetçi oyunlar için yüksek performanslı bilgisayarlar.')
        RETURNING id INTO game_id;

        INSERT INTO salons (name, salon_type, port, description)
        VALUES ('Çalışma Salonu', 'Çalışma Salonu', 5202, 'Ödev, araştırma ve ofis işleri için sessiz alan.')
        RETURNING id INTO study_id;

        INSERT INTO salons (name, salon_type, port, description)
        VALUES ('VIP Salonu', 'VIP Salonu', 5203, 'Geniş masa ve üst düzey donanım sunan özel bölüm.')
        RETURNING id INTO vip_id;

        INSERT INTO computers (salon_id, name, processor, ram, gpu, storage, location, hourly_rate, sort_order) VALUES
            (game_id,  'Atlas-01',  'AMD Ryzen 5 7600',     '16 GB DDR5', 'GeForce RTX 4060',       '1 TB NVMe',   'A sırası 1', 60,  1),
            (game_id,  'Atlas-02',  'AMD Ryzen 5 7600',     '16 GB DDR5', 'GeForce RTX 4060',       '1 TB NVMe',   'A sırası 2', 60,  2),
            (game_id,  'Atlas-03',  'Intel Core i5-14400F', '32 GB DDR5', 'Radeon RX 7700 XT',      '1 TB NVMe',   'B sırası 1', 60,  3),
            (game_id,  'Atlas-04',  'Intel Core i5-14400F', '32 GB DDR5', 'Radeon RX 7700 XT',      '1 TB NVMe',   'B sırası 2', 60,  4),
            (study_id, 'Defne-01',  'Intel Core i3-14100',  '16 GB DDR4', 'Intel UHD 730',          '512 GB SSD',  'Pencere 1',  60,  1),
            (study_id, 'Defne-02',  'Intel Core i3-14100',  '16 GB DDR4', 'Intel UHD 730',          '512 GB SSD',  'Pencere 2',  60,  2),
            (study_id, 'Defne-03',  'AMD Ryzen 5 5600G',    '16 GB DDR4', 'Radeon Vega 7',          '512 GB SSD',  'Duvar 1',    60,  3),
            (vip_id,   'Zirve-01',  'AMD Ryzen 7 7800X3D',  '32 GB DDR5', 'GeForce RTX 4070 Super', '2 TB NVMe',   'Kabin 1',    120, 1),
            (vip_id,   'Zirve-02',  'AMD Ryzen 7 7800X3D',  '32 GB DDR5', 'GeForce RTX 4070 Super', '2 TB NVMe',   'Kabin 2',    120, 2),
            (vip_id,   'Zirve-03',  'Intel Core i7-14700K', '64 GB DDR5', 'GeForce RTX 4080 Super', '2 TB NVMe',   'Kabin 3',    120, 3);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM customers) THEN
        INSERT INTO customers (first_name, last_name, phone) VALUES
            ('Deniz',  'Örnek',   '0500 000 00 01'),
            ('Ekin',   'Deneme',  '0500 000 00 02'),
            ('Toprak', 'Kurgu',   NULL);
    END IF;
END $$;
