# EMMA DiskHealth 1.2

[Code signing policy](SIGNING.md) · [Windows build](https://github.com/alex211JENACHE/EMMA-DISKHEALTH/actions/workflows/windows.yml)

Windows x64 utility for local HDD and NVMe health, temperature, storage and SMART monitoring. The current downloads are unsigned. To uninstall, exit via the tray and use Windows Settings → Apps.

[**Descarcă installerul Windows x64**](https://github.com/alex211JENACHE/EMMA-DISKHEALTH/releases/latest/download/EMMA-DiskHealth-Setup.exe) · [Versiune portabilă](https://github.com/alex211JENACHE/EMMA-DISKHEALTH/releases/latest/download/EMMA-DiskHealth.exe) · [Releases](https://github.com/alex211JENACHE/EMMA-DISKHEALTH/releases)

## Funcții noi

Din **Meniu • Istoric** poți schimba limba (română / engleză), tema, exporta un raport TXT și activa pornirea în zona de notificări. Minimizează pentru a ascunde fereastra. Dublu clic pe pictogramă pentru a o redeschide. Pornirea cu Windows este opțională, fără privilegii administrative.

Selectează un disc și deschide istoricul pentru ultimele 30 de zile. Fiecare zi păstrează temperatura maximă observată și ultima estimare disponibilă de sănătate. Datele încep la prima rulare. Înregistrările sunt locale, în HKCU\Software\EMMA DiskHealth, sub chei derivate din identificatorul discului. Sunt limitate la 30 de zile pentru discurile actualizate. Istoricul rămâne după dezinstalare. Rapoartele exportate pot conține modele și litere de volume.

Aplicația solicită notificări Windows când scade scorul, apar avertizări SMART, sănătatea ajunge la 10% sau temperatura atinge 50 °C pentru HDD și 70 °C pentru celelalte unități. Aceste praguri sunt orientative. Vizibilitatea alertelor depinde de setările Windows.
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


