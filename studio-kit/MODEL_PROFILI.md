# MODEL PROFİLİ — hangi işte hangi model, ne kadar effort

Kit **dengeli profil**le gelir: günlük iş varsayılan ayarda (Opus 5.5, medium); hafif komutlar Sonnet'e ve düşük effort'a, ağır işler Opus'a ve yüksek effort'a kendiliğinden geçer. Ayarların asıl yeri her skill ve agent dosyasının başındaki `model` ve `effort` satırlarıdır; bu dosya onların özetidir.

## Effort ne demek
Effort, modelin cevap vermeden önce ne kadar düşüneceğidir. Yüksek effort daha dikkatli ama daha yavaştır ve kullanım limitinden daha çok yer.
| Effort | Ne için |
|---|---|
| `low` | Hızlı, kontrol ettiğin küçük işler: durum kontrolü, kapanış notu, basit dosya işi |
| `medium` | Günlük iş: kapsamı belli bir özellik, düzenleme, belge (Opus 5.5 / Sonnet 5.5 / Haiku 5.5'in varsayılanı) |
| `high` | Doğrulamanın önemli olduğu işler: hata düzeltme, mimari karar, conflict, denetim |
| `xhigh` | Daha derin akıl yürütme; nadiren, zor ve belirsiz işlerde |
| `max` | En zor işler; aşırı düşünmeye yatkın, genel kullanımda önerilmez |

## Dengeli profil
| Skill (komut) | Model | Effort |
|---|---|---|
| `/setup-check` · `/wrap-up` · `/sandbox-scene` | sonnet | low |
| `/brief` · `/unity-lane` · `/perf-check` | sonnet | medium |
| `/promote` · `/puzzle` · `/asset` · `/blender-lane` · `/ui-lane` · `/director` | oturumdaki model | medium |
| `/mechanic` · `/polish-pass` · `/kit-change` | oturumdaki model | high |
| `/audit` · `/git-fix` | opus | high |

| Yardımcı (agent) | Model | Effort |
|---|---|---|
| design-ref | haiku | low |
| asset-checker | sonnet | low |
| producer · qa-tester · level-designer · art-director | sonnet | medium |
| narrative-writer | opus | medium |
| texture-artist | sonnet | medium |
| mesh-director | opus | high |
| game-designer · gameplay-architect · feel-director | opus | high |
| gameplay-programmer | oturumdaki model | high |
| technical-artist | oturumdaki model | medium |
| 3d-modeler | oturumdaki model | high |

## Bilinmesi gerekenler
- **En büyük tasarruf işin boyudur, model değil:** yönetmen (CLAUDE.md §2) küçük işte yardımcı çağırmaz; her yardımcı çağrısı belgeleri baştan okur. Uzun oturumda her yeni mesaj öncekilerle birlikte işlenir: ilgisiz yeni işe yeni oturumla başla.
- **Komutun ayarı o turla sınırlıdır:** skill'deki `model`/`effort` yalnız komutun çalıştığı cevap boyunca geçerlidir; kullanıcı yeni mesaj yazınca oturumun ayarına dönülür. Bütün oturum ağır bir iş olacaksa başta `/effort high`, bitince `/effort auto`.
- **Yardımcıların ayarı** her çağrıda kendi dosyasındaki değerle çalışır.
- **Proje ayarına model yazılmaz:** `.claude/settings.json`'a `model` koymak herkesin `/model` seçimini ezer. Kit bunu bilerek yapmaz.
- `/model` seçimi kullanıcı ayarına kaydedilir ve sonraki oturumlarda da geçerli kalır; varsayılana dönmek `/model default`.
- **Fable 5.1** (`/model fable`) ve **fast mode** (`/fast`) planına göre usage credits (ek ücret) olarak faturalanabilir; Fable önce onay sorar. Kit bunları hiçbir komutta kullanmaz; çok zor, belirsiz kök neden araştırmalarında insan bilerek seçer.
- Bir alias kuruluşun izin listesinde yoksa ya da plan desteklemiyorsa oturum kendi modelinde kalır.

## Alternatif profiller (değiştirmek için ilgili dosyaların başlığını düzenle, CHANGELOG'a yaz)
| Profil | Ne zaman | Fark |
|---|---|---|
| **Tasarruflu** | Kullanım limiti sık doluyor (ör. Pro planı) | Günlük işte `/model sonnet`; game-designer, narrative-writer, feel-director → sonnet; yalnız gameplay-architect, `/audit` ve `/git-fix` opus |
| **Dengeli** (varsayılan) | Çoğu ekip | Yukarıdaki tablo |
| **Kalite** | Limit sorun değil (ör. Max planı), kritik dönem | Günlük iş `/effort high`; gameplay-architect ve game-designer `xhigh`; qa-tester ve art-director opus |

Kaynak: Claude Code belgeleri — model configuration, skills, subagents (code.claude.com/docs), 9 Ekim 2026'da okundu.
