# GrenadeKboom

SCP: Secret Laboratory (SCP:SL 14.1) ve EXILED 9.14+ için geliştirilmiş, el bombası (HE Grenade) pimi ve patlama süresi (cooking / fuse) takip eklentisi.

---

## 📌 Özellikler

- **El Bombası Pişirme (Grenade Cooking):** Oyuncu bombanın pimini çektiği (fırlatmaya hazırlandığı) anda 5 saniyelik geri sayım başlar. Bombayı elinizde ne kadar tutarsanız, fırlattığınızda kalan süre kadar sonra patlar.
- **Hemen Patlama:** Pimi çektikten sonra ~4.5 saniye elinizde tutup fırlatırsanız, bomba hedefe ulaştığı an anında patlar.
- **İptal Desteği (Cancel Throw):** Oyuncu fırlatmayı iptal ederse sayaç durdurulur ve kaynaklar temizlenir.
- **Ölüm Durumu (Death Cleanup):** Elinde pimi çekilmiş el bombasıyla ölen oyuncunun bombası güvenli bir şekilde silinir.

---

## 🛠️ Kurulum

`GrenadeKboom.dll` dosyasını sunucunuzun EXILED eklenti klasörüne atın:

- **Windows:** `%appdata%\EXILED\Plugins\`
- **Linux:** `~/.config/EXILED/Plugins/`

---

## ⚙️ Yapılandırma (Config / global.yml)

Sunucu açıldığında otomatik oluşturulan config ayarları:

```yaml
grenade_kboom:
  # Eklenti aktif mi?
  is_enabled: true
  # Hata ayıklama modu (fuse süresini sunucu konsoluna yazar)
  debug: false
```

---

## 🎮 Nasıl Çalışır?

| Eylem | Açıklama |
| :--- | :--- |
| **Pimi Çekme (`BeginThrow`)** | 5 saniyelik geri sayım arka planda başlar. |
| **Fırlatma (`WeakThrow` / `FullForceThrow`)** | O ana kadar geçen süre hesaplanır; elinizde ne kadar beklettiyseniz bomba fırlatıldıktan o kadar kısa sürede patlar. |
| **İptal Etme (`CancelThrow`)** | Geri sayım temizlenir. |
| **Ölüm (`OnDying`)** | El bombası temizlenir. |

---

## 📋 Gereksinimler

- **SCP: Secret Laboratory:** 14.1+
- **EXILED:** 9.14.2+
