# Installation sans le CLI

Générer une clé unique pour le JWT directement dans le presse-papiers
```ps
$b = New-Object byte[] 64
(New-Object System.Security.Cryptography.RNGCryptoServiceProvider).GetBytes($b)
[Convert]::ToBase64String($b) | Set-Clipboard
```
Copier le fichier .env.example en .env et coller la clé après le 'JWT_KEY='

## Avec PostgreSQL

## Installation
```ps
docker compose up -d --build
```
### Réinitialisation de la base de données
```ps
psql "postgresql://postgres:invoicika!123@localhost:5433/invoicikaDb" -f ./_tools/db_backups/Backup_invoicika_004.sql
```

## Sans PostgreSQL
Franchement ? Sans regret ?

## Installation
```ps
docker compose up -d --build
```
### Réinitialisation de la base de données
Sans PostgreSQL
```ps
docker compose down -v ; docker compose up -d --build
```
ou
```ps
docker compose cp .\db_backups\Backup_invoicika_004.sql db:/tmp/backup.sql
docker compose cp .\db_backups\truncdb.sql db:/tmp/truncdb.sql
docker compose exec db psql -U postgres -d invoicikaDb -f /tmp/truncdb.sql
docker compose exec db psql -U postgres -d invoicikaDb -f /tmp/backup.sql
docker compose exec db rm /tmp/backup.sql
docker compose exec db rm /tmp/truncdb.sql
```