// Çalışan Backend'e gerçek HTTP istekleri göndererek iş kurallarını sınar.
//
// Kullanım:  node scripts/api-test.mjs <yönetici şifresi>
//
// UYARI: Veritabanına test kayıtları ekler (geçmiş ve ödeme kayıtları silinmez).
// Yalnızca geliştirme veritabanında çalıştırın.

import net from 'node:net'

const API = 'http://localhost:5050/api'
const FIRST_PASSWORD = 'Admin123!'
const password = process.argv[2]

if (!password) {
  console.error('Kullanım: node scripts/api-test.mjs <yönetici şifresi>')
  process.exit(1)
}

let cookie = ''
let passed = 0
let failed = 0

function check(name, condition, detail = '') {
  if (condition) {
    passed++
    console.log(`  ok   ${name}`)
  } else {
    failed++
    console.log(`  HATA ${name} ${detail}`)
  }
}

async function call(method, path, body, headers = {}) {
  const response = await fetch(API + path, {
    method,
    headers: { cookie, 'content-type': 'application/json', ...headers },
    body: body === undefined ? undefined : JSON.stringify(body),
  })
  const setCookie = response.headers.get('set-cookie')
  if (setCookie) cookie = setCookie.split(';')[0]
  const text = await response.text()
  return { status: response.status, body: text ? JSON.parse(text) : null }
}

async function expectStatus(name, expected, method, path, body, headers) {
  const result = await call(method, path, body, headers)
  check(name, result.status === expected, `beklenen ${expected}, gelen ${result.status}: ${JSON.stringify(result.body)}`)
  return result.body
}

async function getPage(url) {
  try {
    const response = await fetch(url)
    return { status: response.status, text: await response.text() }
  } catch {
    return { status: 0, text: '' }
  }
}

const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms))
const nearlyEqual = (a, b) => Math.abs(a - b) < 0.000002

// ------------------------------------------------------------------ Giriş
console.log('\nGiriş')
await expectStatus('Girişsiz erişim 401', 401, 'GET', '/salons/getSalons')
await expectStatus('Yanlış şifre 401', 401, 'POST', '/auth/postLogin', { username: 'admin', password: 'yanlis' })

let login = await call('POST', '/auth/postLogin', { username: 'admin', password })
if (login.status === 401) {
  login = await call('POST', '/auth/postLogin', { username: 'admin', password: FIRST_PASSWORD })
  check('İlk şifreyle giriş', login.status === 200 && login.body.mustChangePassword)
  await expectStatus('Şifre değişmeden panel 403', 403, 'GET', '/salons/getSalons')
  await expectStatus('Tekrarı farklı şifre 400', 400, 'POST', '/auth/postChangePassword', {
    currentPassword: FIRST_PASSWORD, newPassword: password, newPasswordRepeat: password + 'x',
  })
  await expectStatus('Şifre değiştirildi', 200, 'POST', '/auth/postChangePassword', {
    currentPassword: FIRST_PASSWORD, newPassword: password, newPasswordRepeat: password,
  })
}
await expectStatus('Giriş sonrası erişim', 200, 'GET', '/salons/getSalons')
await expectStatus('Tanınmayan siteden yazma 403', 403, 'POST', '/auth/postLogout', undefined, { origin: 'http://localhost:9999' })

// ------------------------------------------------------------------ Salonlar
console.log('\nSalonlar ve portlar')
const salons = await expectStatus('Salon listesi', 200, 'GET', '/salons/getSalons')
for (const salon of salons) {
  const page = await getPage(salon.address)
  check(`${salon.address} dinleniyor`, salon.isHostRunning && page.status !== 0)
}

const salonBody = (port, name = 'Test Salonu') => ({ name, salonType: 'Test', address: `http://localhost:${port}`, description: '' })
const salon = await expectStatus('Salon oluşturma 201', 201, 'POST', '/salons/postSalon', salonBody(5291))
check('Yeni port gerçekten açıldı', (await getPage('http://localhost:5291')).status !== 0)
await expectStatus('Aynı port 409', 409, 'POST', '/salons/postSalon', salonBody(5291))
await expectStatus('Uzak adres 400', 400, 'POST', '/salons/postSalon', { ...salonBody(5292), address: 'http://10.0.0.1:5292' })
await expectStatus('API portu 409', 409, 'POST', '/salons/postSalon', salonBody(5050))
await expectStatus('Panel portu 409', 409, 'POST', '/salons/postSalon', salonBody(5173))

for (const host of ['127.0.0.1', '0.0.0.0']) {
  const otherProgram = net.createServer()
  await new Promise((resolve) => otherProgram.listen(5293, host, resolve))
  await expectStatus(`Başka programın portu (${host}) 409`, 409, 'POST', '/salons/postSalon', salonBody(5293))
  await new Promise((resolve) => otherProgram.close(resolve))
}

await expectStatus('Port değiştirme', 200, 'PUT', `/salons/${salon.id}/putSalon`, salonBody(5292))
check('Eski port kapandı', (await getPage('http://localhost:5291')).status === 0)
check('Yeni port açıldı', (await getPage('http://localhost:5292')).status !== 0)
const resolved = await expectStatus('Porttan salon bulma', 200, 'GET', '/salons/getResolvePort/5292')
check('Doğru salon bulundu', resolved.id === salon.id)

// ------------------------------------------------------------------ Bilgisayarlar
console.log('\nBilgisayarlar')
const computerBody = (name, hourlyRate = 60) => ({
  salonId: salon.id, name, processor: 'Test CPU', ram: '16 GB', gpu: 'Test GPU', storage: '1 TB', location: 'T1', hourlyRate,
})
await expectStatus('Olmayan salona ekleme 404', 404, 'POST', '/computers/postComputer', { ...computerBody('X'), salonId: 999999 })
await expectStatus('Salon seçmeden ekleme 400', 400, 'POST', '/computers/postComputer', { ...computerBody('X'), salonId: 0 })
await expectStatus('Negatif ücret 400', 400, 'POST', '/computers/postComputer', computerBody('X', -5))
const pc1 = await expectStatus('Bilgisayar ekleme 201', 201, 'POST', '/computers/postComputer', computerBody('Test-01'))
const pc2 = await expectStatus('İkinci bilgisayar', 201, 'POST', '/computers/postComputer', computerBody('Test-02'))
check('URL otomatik oluştu', pc1.simulationUrl === `http://localhost:5292/computer/${pc1.id}`)
check('Yeni bilgisayar kapalı', pc1.status === 'Off')
await expectStatus('Bilgisayarlı salon silinemez 409', 409, 'DELETE', `/salons/${salon.id}/deleteSalon`)

await expectStatus('Sıralama kaydı', 204, 'PUT', '/computers/putReorder', { salonId: salon.id, computerIds: [pc2.id, pc1.id] })
const reordered = await expectStatus('Sıralı liste', 200, 'GET', `/computers/getComputers?salonId=${salon.id}`)
check('Sıralama korundu', reordered[0].id === pc2.id && reordered[1].id === pc1.id)
await expectStatus('Eksik sıralama 409', 409, 'PUT', '/computers/putReorder', { salonId: salon.id, computerIds: [pc1.id] })

await expectStatus('Toplu fiyat', 204, 'PUT', '/computers/putBulkPrice', { computerIds: [pc1.id, pc2.id], hourlyRate: 90 })
await expectStatus('Bulunamayan bilgisayarla toplu fiyat 404', 404, 'PUT', '/computers/putBulkPrice', { computerIds: [pc1.id, 999999], hourlyRate: 10 })
const priced = await expectStatus('Fiyat okuma', 200, 'GET', `/computers/${pc1.id}/getComputer`)
check('Hatalı toplu işlem hiçbir fiyatı değiştirmedi', priced.hourlyRate === 90)

const otherSalon = salons[0]
const moved = await expectStatus('Başka salona taşıma', 200, 'PUT', `/computers/${pc2.id}/putMove`, { salonId: otherSalon.id })
check('Taşınınca URL değişti', moved.simulationUrl.startsWith(otherSalon.address + '/'))
await expectStatus('Geri taşıma', 200, 'PUT', `/computers/${pc2.id}/putMove`, { salonId: salon.id })

// ------------------------------------------------------------------ Müşteriler
console.log('\nMüşteriler')
const suffix = String(Date.now()).slice(-7)
const customerBody = { firstName: 'İlkay', lastName: `Test${suffix}`, phone: `0555 ${suffix}` }
const customer = await expectStatus('Müşteri ekleme 201', 201, 'POST', '/customers/postCustomer', customerBody)
await expectStatus('Adsız müşteri 400', 400, 'POST', '/customers/postCustomer', { ...customerBody, firstName: '' })
await expectStatus('Mükerrer müşteri 409', 409, 'POST', '/customers/postCustomer', { ...customerBody, firstName: 'ilkay' })
const duplicate = await expectStatus('Onayla mükerrer kayıt 201', 201, 'POST', '/customers/postCustomer', { ...customerBody, allowDuplicate: true })
const byName = await expectStatus('İsimle arama', 200, 'GET', `/customers/getCustomers?search=${encodeURIComponent('ilkay test' + suffix)}`)
check('Türkçe İ/i araması', byName.length === 2)
const byPhone = await expectStatus('Telefonla arama', 200, 'GET', `/customers/getCustomers?search=0555${suffix}`)
check('Boşluksuz telefon araması', byPhone.length === 2)

// ------------------------------------------------------------------ Kiralama
console.log('\nKiralama')
const race = await Promise.all([
  call('POST', '/rentals/postStart', { computerId: pc1.id, customerId: customer.id }),
  call('POST', '/rentals/postStart', { computerId: pc1.id, customerId: duplicate.id }),
  call('POST', '/rentals/postStart', { computerId: pc2.id, customerId: customer.id }),
])
const started = race.filter((result) => result.status === 201)
check('Eş zamanlı isteklerde çakışanlar 409', race.every((result) => [201, 409].includes(result.status)) && started.length < 3)
for (const result of started) await call('POST', `/rentals/${result.body.id}/postCancel`)

const cancelled = await expectStatus('İptal kaydı', 200, 'GET', `/rentals/${started[0].body.id}/getRental`)
check('İptalde ücret sıfır', cancelled.status === 'Cancelled' && cancelled.totalAmount === 0 && cancelled.paymentStatus === 'None')

const rental = await expectStatus('Kiralama başlatma 201', 201, 'POST', '/rentals/postStart', { computerId: pc1.id, customerId: customer.id })
await expectStatus('Aynı bilgisayara ikinci kiralama 409', 409, 'POST', '/rentals/postStart', { computerId: pc1.id, customerId: duplicate.id })
await expectStatus('Aynı müşteriye ikinci kiralama 409', 409, 'POST', '/rentals/postStart', { computerId: pc2.id, customerId: customer.id })
await expectStatus('Aktif bilgisayar silinemez 409', 409, 'DELETE', `/computers/${pc1.id}/deleteComputer`)
await expectStatus('Aktif bilgisayar taşınamaz 409', 409, 'PUT', `/computers/${pc1.id}/putMove`, { salonId: otherSalon.id })
await expectStatus('Aktif müşteri silinemez 409', 409, 'DELETE', `/customers/${customer.id}/deleteCustomer`)
await expectStatus('Bitmeden tahsilat 409', 409, 'POST', '/payments/postCollect', { rentalId: rental.id, option: 'Cash' })

await expectStatus('Aktifken fiyat değişikliği', 204, 'PUT', '/computers/putBulkPrice', { computerIds: [pc1.id], hourlyRate: 500 })
let live = await expectStatus('Anlık durum', 200, 'GET', `/rentals/${rental.id}/getLive`)
check('Aktif kiralamanın fiyatı değişmedi', live.hourlyRate === 90)

check('Kilitleme', (await expectStatus('lock', 200, 'POST', `/rentals/${rental.id}/postLock`)).isLocked)
check('Kilit açma', !(await expectStatus('unlock', 200, 'POST', `/rentals/${rental.id}/postUnlock`)).isLocked)
await call('POST', `/rentals/${rental.id}/postLock`)
const restarted = await expectStatus('Yeniden başlatma', 200, 'POST', `/rentals/${rental.id}/postRestart`)
check('Yeniden başlatınca masaüstü ve süre sürüyor', !restarted.isLocked && restarted.status === 'Active' && restarted.startedAt === rental.startedAt)

await wait(1500)
const paused = await expectStatus('Duraklatma', 200, 'POST', `/rentals/${rental.id}/postPause`)
await expectStatus('İkinci duraklatma 409', 409, 'POST', `/rentals/${rental.id}/postPause`)
const pausedComputer = await expectStatus('Duraklatılmış bilgisayar', 200, 'GET', `/computers/${pc1.id}/getComputer`)
check('Durum Paused', pausedComputer.status === 'Paused')
await wait(2500)
live = await expectStatus('Duraklatılmışken durum', 200, 'GET', `/rentals/${rental.id}/getLive`)
check('Duraklatılınca süre ilerlemedi', live.elapsedMilliseconds === paused.elapsedMilliseconds || Math.abs(live.elapsedMilliseconds - paused.elapsedMilliseconds) < 20)
await expectStatus('Devam ettirme', 200, 'POST', `/rentals/${rental.id}/postResume`)
await wait(1200)

const [endA, endB] = await Promise.all([
  call('POST', `/rentals/${rental.id}/postComplete`),
  call('POST', `/rentals/${rental.id}/postShutdown`),
])
const ended = await expectStatus('Sonlanan kiralama', 200, 'GET', `/rentals/${rental.id}/getRental`)
check('İki ekrandan sonlandırma tek sonuç verdi',
  [endA, endB].some((r) => r.status === 200) && [endA, endB].every((r) => r.status === 200 ? r.body.totalAmount === ended.totalAmount : r.status === 409))
check('Tutar = ücret x saniye / 3600', nearlyEqual(ended.totalAmount, (90 * ended.billableSeconds) / 3600), JSON.stringify(ended))
check('Süre duraklatmayı içermiyor', ended.billableSeconds >= 2 && ended.billableSeconds <= 4, String(ended.billableSeconds))
check('Tahsilata kadar bilgisayar açık', (await call('GET', `/computers/${pc1.id}/getComputer`)).body.status === 'InUse')

// ------------------------------------------------------------------ Ödeme
console.log('\nÖdeme ve borç')
const before = (await call('GET', '/reports/getSummary')).body
await expectStatus('Kısmi tahsilat 400', 400, 'POST', '/payments/postCollect', { rentalId: rental.id, option: 'Cash', amount: ended.totalAmount / 2 })
await expectStatus('Yöntemsiz tahsilat 400', 400, 'POST', '/payments/postCollect', { rentalId: rental.id })
const payments = await Promise.all([1, 2, 3].map(() => call('POST', '/payments/postCollect', { rentalId: rental.id, option: 'Cash' })))
check('Eş zamanlı tahsilat yalnızca bir kez geçti', payments.filter((r) => r.status === 200).length === 1)
check('Tahsilat sonrası bilgisayar kapandı', (await call('GET', `/computers/${pc1.id}/getComputer`)).body.status === 'Off')

async function rentAndSettle(option) {
  const newRental = await call('POST', '/rentals/postStart', { computerId: pc1.id, customerId: customer.id, acceptDebtWarning: true })
  await wait(1100)
  const finished = await call('POST', `/rentals/${newRental.body.id}/postComplete`)
  const settled = await call('POST', '/payments/postCollect', { rentalId: newRental.body.id, option })
  check(`${option} ile kapatma`, settled.status === 200, JSON.stringify(settled.body))
  return finished.body
}

const cardRental = await rentAndSettle('Card')
const debts = [await rentAndSettle('Debt'), await rentAndSettle('Debt'), await rentAndSettle('Debt')]
await expectStatus('Borçlu müşteri silinemez 409', 409, 'DELETE', `/customers/${customer.id}/deleteCustomer`)
await expectStatus('Borç uyarısı onaysız 409', 409, 'POST', '/rentals/postStart', { computerId: pc1.id, customerId: customer.id })

const midway = (await call('GET', '/reports/getSummary')).body
const debtTotal = debts.reduce((sum, debt) => sum + debt.totalAmount, 0)
check('Borç tahsilat sayılmadı', nearlyEqual(midway.totalCollected - before.totalCollected, ended.totalAmount + cardRental.totalAmount))
check('Kart ayrı raporlandı', nearlyEqual(midway.cardCollected - before.cardCollected, cardRental.totalAmount))
check('Bekleyen borç arttı', nearlyEqual(midway.pendingDebt - before.pendingDebt, debtTotal))
check('Toplam hesap doğru', nearlyEqual(midway.totalBilled - before.totalBilled, ended.totalAmount + cardRental.totalAmount + debtTotal))

const single = await expectStatus('Tek borç kapatma 201', 201, 'POST', '/payments/postCollectDebts', { customerId: customer.id, rentalIds: [debts[0].id], method: 'Card' })
check('Tek borç tutarı', nearlyEqual(single.totalAmount, debts[0].totalAmount) && single.allocations.length === 1)
await expectStatus('Aynı borç ikinci kez 409', 409, 'POST', '/payments/postCollectDebts', { customerId: customer.id, rentalIds: [debts[0].id], method: 'Card' })
await expectStatus('Kısmi borç ödemesi 400', 400, 'POST', '/payments/postCollectDebts', { customerId: customer.id, method: 'Cash', amount: 0.01 })
const all = await expectStatus('Bütün borçları kapatma 201', 201, 'POST', '/payments/postCollectDebts', { customerId: customer.id, method: 'Cash' })
check('Tek ödeme iki borcu kapattı', all.allocations.length === 2 && nearlyEqual(all.totalAmount, debts[1].totalAmount + debts[2].totalAmount))
check('Müşterinin borcu kalmadı', (await call('GET', `/customers/${customer.id}/getCustomer`)).body.totalDebt === 0)

// ------------------------------------------------------------------ Raporlar
console.log('\nRaporlar')
for (const groupBy of ['daily', 'weekly', 'monthly']) await expectStatus(`Gelir (${groupBy})`, 200, 'GET', `/reports/getRevenue?from=2026-01-01&to=2027-01-01&groupBy=${groupBy}`)
await expectStatus('Ters tarih aralığı 400', 400, 'GET', '/reports/getSummary?from=2026-12-20&to=2026-12-01')
await expectStatus('Bozuk tarih 400', 400, 'GET', '/reports/getSummary?from=abc')
const usage = await expectStatus('Bilgisayar kullanımı', 200, 'GET', '/reports/getComputerUsage')
check('İptal kullanım sayılmadı', usage.find((item) => item.computerId === pc1.id).rentalCount === 5)
await expectStatus('Borç raporu', 200, 'GET', '/reports/getDebts')
await expectStatus('Panel özeti', 200, 'GET', '/dashboard/getSummary')

// ------------------------------------------------------------------ Arşiv
console.log('\nSilme ve geçmişin korunması')
await expectStatus('Yeniden adlandırma', 200, 'PUT', `/computers/${pc1.id}/putComputer`, computerBody('Yeni-Ad'))
await expectStatus('Bilgisayar silme 204', 204, 'DELETE', `/computers/${pc1.id}/deleteComputer`)
await expectStatus('Silinen bilgisayar 404', 404, 'GET', `/computers/${pc1.id}/getComputer`)
await expectStatus('Müşteri silme 204', 204, 'DELETE', `/customers/${customer.id}/deleteCustomer`)
await call('DELETE', `/computers/${pc2.id}/deleteComputer`)
await expectStatus('Boş salon silme 204', 204, 'DELETE', `/salons/${salon.id}/deleteSalon`)
check('Silinen salonun portu kapandı', (await getPage('http://localhost:5292')).status === 0)
const history = await expectStatus('Geçmiş kayıt', 200, 'GET', `/rentals/${rental.id}/getRental`)
check('Geçmiş eski adları koruyor',
  history.computerName === 'Test-01' && history.salonPort === 5292 && history.computerArchived && history.customerArchived && history.salonArchived)
const reuse = await expectStatus('Silinen port yeniden kullanılabilir', 201, 'POST', '/salons/postSalon', salonBody(5292))
await call('DELETE', `/salons/${reuse.id}/deleteSalon`)
const freshCustomer = await expectStatus('Aynı adla yeni müşteri', 201, 'POST', '/customers/postCustomer', { ...customerBody, allowDuplicate: true })
check('Yeni müşteriye eski geçmiş bağlanmadı', freshCustomer.id !== customer.id && freshCustomer.rentalCount === 0)
await expectStatus('Geçmişsiz müşteri silme 204', 204, 'DELETE', `/customers/${freshCustomer.id}/deleteCustomer`)
await call('DELETE', `/customers/${duplicate.id}/deleteCustomer`)

await expectStatus('Çıkış 204', 204, 'POST', '/auth/postLogout')
await expectStatus('Çıkış sonrası 401', 401, 'GET', '/salons/getSalons')

console.log(`\nSonuç: ${passed} başarılı, ${failed} hatalı`)
process.exit(failed === 0 ? 0 : 1)
