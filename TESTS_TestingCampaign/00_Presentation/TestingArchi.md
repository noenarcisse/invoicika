# Architecture de la campagne de tests

## JIRA
Les Epics regroupent des sections exposées par le site dans le menu. Cela permet de cadrer une forme de découpe par fonctionnalités et de tester verticalement ("Users" va du frontend jusqu'à la base de données).
Cela me permet de rapidement passer en blocage des zones de tests qui ne respectent pas les critères d'entrée.

Le Label "Scouting" permet de grouper les éléments trouvés pendant la phase de scouting. Les reports faits pendant cette phase sont de l'exploration courte et requièrent un second passage après tri des règles métier.

## Squash
Le SquashTM centralise la campagne de test et les designs, exécutions, rapports, etc.
Il montre les exigences, RM et autres règles non fonctionnelles (voir Exigences non fonctionnelles dans l'orientation de la stratégie)

## Tests externes
Tous les tests de la campagne utilisant des outils externes se situent dans un dossier de tests externes. Cela inclut : des fichiers SQL, des fichiers YAML de Bruno, des scripts E2E de Playwright.

## Tests internes
Les tests qui ont des dépendances ou qui doivent se rattacher au projet dev viennent se greffer en suivant l'architecture de l'écosystème ciblé:
<!-- draft:  oui dans le principe mais pas mis en application de cette maniere dans la réalité -->
- .spec.ts pour les composants avec Angular & Jasmine
- /App.Tests/ pour les composants en .NET
- /Db.Tests/ pour les tests d'intégration de DB
