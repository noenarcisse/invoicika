# Invoicika - Testing

## Installation

Installer Docker<br>
https://www.docker.com/products/docker-desktop/

```ps
git clone https://github.com/noenarcisse/invoicika.git ; cd invoicika
```

Télécharger le cli.exe et le placer dans le repository<br>
https://github.com/noenarcisse/invoicika/releases <br>

### Avec le CLI (recommandé)
Docker doit être installé

Télécharger le CLI

Générer une clé unique pour le JWT directement dans le presse-papiers
```ps
$b = New-Object byte[] 64
(New-Object System.Security.Cryptography.RNGCryptoServiceProvider).GetBytes($b)
[Convert]::ToBase64String($b) | Set-Clipboard
```
Copier le fichier .env.example en .env et coller la clé après le 'JWT_KEY='

Depuis la racine du projet Invoicika :
```ps
./cli.exe -install
```
En cas de reset de la base de données : 
```ps
./cli.exe -reset
```
### Sans le CLI
voir : https://github.com/noenarcisse/invoicika/blob/main/README_alt_install.md

## Documentation
| couche / ressource | url |
|---|---|
| frontend | http://localhost:4444 |
| backend | http://localhost:5000 |
| swagger | http://localhost:5000/swagger |
| database | http://localhost:5433 |
| jira | https://onepushman.atlassian.net/jira |
| squash | http://localhost:8090/squash |

| username | password | role
|---|---|---|
| admin | admin | Admin
| Jacques Houille | cestokay | Employee
| Godefroy De Montmirail | quetrepassesijefaiblis | Employee
| Jacques Henri | ??? | Inactive
| AFK | zzz | Inactive

## SquashTM
https://github.com/noenarcisse/squash_invoicika

## PrompTS
https://github.com/noenarcisse/invoicika_prompt


## Présentation de l'application
https://github.com/noenarcisse/invoicika/blob/main/TESTS_TestingCampaign/00_Presentation/Application.md

## Modifications apportées au projet initial
https://github.com/noenarcisse/invoicika/blob/main/TESTS_TestingCampaign/00_Presentation/Modifications.md

## **Testing Stack**
https://github.com/noenarcisse/invoicika/blob/main/TESTS_TestingCampaign/00_Presentation/TestingStack.md