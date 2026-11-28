$ExePath = "C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2/SlayTheSpire2.exe"
$TotalPlayers = 3

Start-Process $ExePath -ArgumentList "-fastmp host_standard"

$NumClients = $TotalPlayers - 2

for ($i = 0; $i -le $NumClients; $i++) {
    $cid = 1000 + $i
    Start-Process $ExePath -ArgumentList "-fastmp join -clientId $cid"
}