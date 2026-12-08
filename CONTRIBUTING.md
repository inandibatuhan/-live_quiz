# Bireysel Çalışma ve Git Rehberi

Bu ders kapsamında **"Bireysel Modüler Proje ve Haftalık Canlı Kontrol"** modeline geçilmiştir. 
- Takım bağımlılığı yoktur; her öğrenci projeyi **kendi ortamında** bağımsız olarak geliştirir.
- Notlar, her hafta ders saatinde yapılacak **3-4 dakikalık bire bir canlı kontrol** ve hocanın vereceği **canlı kod müdahalesi (mutation test)** üzerinden verilecektir (ayrı bir final sınavı/projesi yoktur).

---

## 📦 1. İlk Kurulum: Projeyi Kendi GitHub Hesabınıza Alma (Şablon / Template)

Projeyi doğrudan hocanın reposunda geliştirmeyeceksiniz; GitHub şablon özelliği ile tek tıkla kendi GitHub hesabınıza kopyalayacaksınız.

### Adım 1: Şablonu Kullanarak Kendi Reponuzu Oluşturun
1. Hocanın GitHub reposuna gidin: **`https://github.com/zeynelsamak/live_quiz`**
2. Sayfanın sağ üst tarafında bulunan yeşil **`Use this template`** butonuna tıklayın.
3. **`Create a new repository`** seçeneğini seçin.
4. Repository name alanına **`live_quiz`** yazın.
5. Görünürlüğü mutlaka **`Private`** (Gizli) olarak seçin.
6. **`Create repository`** butonuna tıklayın. Artık proje tüm dosyalarıyla sizin kendi GitHub hesabınızdadır!

### Adım 2: Kendi Bilgisayarınıza Klonlayın
Terminalinizi açın ve kendi hesabınızda oluşan bu yeni repoyu bilgisayarınıza indirin:
```bash
git clone https://github.com/<GITHUB-KULLANICI-ADINIZ>/live_quiz.git
cd live_quiz
```

### Adım 3: Hocanın Ana Reposunu "Upstream" Olarak Ekleyin
Hoca ana projeye yeni bir haftalık şablon, dosya veya rehber eklediğinde tek komutla alabilmeniz için ana repoyu projenize bağlayın:
```bash
git remote add upstream https://github.com/zeynelsamak/live_quiz.git
```

Kontrol etmek için:
```bash
git remote -v
```
*(origin olarak kendi GitHub adresinizi, upstream olarak hocanın adresini görmelisiniz).*

---

## 🔄 2. Hoca Yeni Bir Hafta veya Şablon Paylaştığında Ne Yapacaksınız?

Hoca ana repoda (`upstream`) yeni bir güncelleme veya haftalık görev şablonu paylaştığında terminalinizde şu komutu çalıştırmanız yeterlidir:
```bash
git pull upstream main
git push origin main
```
Böylece hocanın eklediği yeni dosyalar kendi reponuza otomatik olarak çekilir.

---

## 💻 3. Haftalık Görevleri Yapma ve Kendi Reponuza Yükleme

1. İlgili haftanın görev dokümanını okuyun (Örn: `docs/hafta1-bireysel-login-register.md`).
2. Kodlarınızı yazın, testlerinizi çalıştırın:
   ```bash
   dotnet test backend/live_quiz.sln
   ```
3. İşiniz bittiğinde kendi GitHub reponuza gönderin:
   ```bash
   git add .
   git commit -m "feat: login akisi ve testleri tamamlandi"
   git push origin main
   ```
*(Kendi reponuzda çalıştığınız için kimseyle çakışma yaşamazsınız, PR açıp birinin onaylamasını beklemeniz gerekmez).*

---

## ⏱️ 4. Dersteki Canlı Kontrol (3-4 Dakikalık Sınav) Nasıl Olacak?

Her hafta ders saatinde hoca her öğrenciyi sırayla kontrol edecektir:

1. **Çalıştırma:** Öğrenci kendi bilgisayarında backend (`http://localhost:5249/swagger`) ve frontend (`http://localhost:5173`) uygulamalarını çalışır halde hocaya gösterir.
2. **Kod İnceleme:** Hoca öğrencinin yazdığı kodları ve GitHub commit geçmişini inceler, öğrenciye neyi neden yazdığını sorar (1-2 dakika).
3. **Canlı Kod Müdahalesi (Mutation Test):** Hoca öğrenciye derste anında yapması için **küçük bir değişiklik görevi** verir (Örn: *"Şifre validasyonunu 6 karakterden 8 karaktere çıkar"*, *"Kayıt ekranına telefon alanı ekle"*, *"Giriş başarılı olduğunda ekranda üyelik tarihi de gözüksün"*).
4. Öğrenci bu değişikliği hocanın önünde 2-3 dakika içinde kodlayıp çalıştırarak gösterir.
5. Puan doğrudan bu performansa göre verilir.
