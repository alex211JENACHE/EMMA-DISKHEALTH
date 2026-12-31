# EMMA DiskHealth

![EMMA DiskHealth](assets/icon.png)

Monitor local pentru HDD SATA și SSD NVMe, cu interfață în română pentru Windows x64.

## Utilizare

Din Releases descarcă EMMA-DiskHealth-Setup.exe pentru instalare sau EMMA-DiskHealth.exe pentru rulare directă. Executabilele sunt nesemnate. Pentru acces SMART la HDD apasă **SMART HDD (admin)** și confirmă solicitarea Windows.

Selectează un disc pentru temperatură, ore și detalii SMART. Panoul se actualizează la două minute. Portocaliul semnalează inclusiv volumele cu mai puțin de 10% liber. Totalurile exclud dispozitivele USB. Spațiul liber și ocupat este calculat pentru volume cu literă.

## Interpretare

- HDD — scor estimat pe baza atributelor 5, 10, 196, 197 și 198. Se înmulțesc factorii rămași după aplicarea ponderilor și limitelor inspirate din [metoda Hard Disk Sentinel](https://www.hdsentinel.com/help/en/52_cond.html). Sunt necesare cel puțin atributele 5, 197 și 198. Rezultatele pot diferi între programe și modele.
- NVMe — viața estimată este 100 minus procentul de uzură raportat de controller, cu minimum zero.
- Orele ATA presupun că atributul 9 este exprimat în ore. Unele modele folosesc alte unități. Un câmp gol sau marcat cu liniuță indică date indisponibile.
- Un scor de 100% nu garantează funcționarea viitoare. Păstrează copii de siguranță.

## Compilare și testare

Pe Windows x64 cu .NET Framework 4.8, rulează din PowerShell:

    .\build.ps1

Scriptul produce aplicația și installerul în bin și testează decodarea SMART cu date simulate. Pictograma este deja inclusă. Pentru regenerare, rulează scriptul Python din assets dintr-un director care conține subdirectorul work.
