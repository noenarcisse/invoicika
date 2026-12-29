# CONCLUSIONS
## Conclusions de l'audit et de la campagne de test
<!-- draft a revoir d'ici les corrections :d -->
No Go ?

<!-- draft ajouter les données des reports -->
[Reporting]

Nombreux bug critiques avec des risques majeurs (fuites de données sensibles, manquements à de la sécurité minimale, mauvaise mise en place de règles métier, infractions à la législation, etc.)

Pas de gestion de devises empêche une utilisation internationale
La devise utilisée est le dollar, en dissonance complète avec le principe de TVA

Valeurs limites de la TVA pourraient être mieux alignées avec la réalité des normes européennes (min 15% + quelques exceptions de taux réduits) et de la réalité des TVA dans la pratique en EU (max 27% en Hongrie)

Aucun respect de conformité quelconque avec l'UE.

Impossible d'émettre une facture avec plusieurs taux différents selon les produits.


Application de la norme : EN 16931 spécifique aux factures électroniques permettrait de rendre l'app plus utile à long terme, une intégration avec Peppol permettrait de rendre l'app utilisable en B2B et B2G. En l'état actuel, c'est impossible.

Aucune sécurité pour sauvegarder les factures à tout prix pour les 10 prochaines années

## Conclusions du projet

<!-- draft !! faut continuer ici le recap ! -->
### Ce que je referais à l'identique :
- Un démarrage rapide et l'ajout des outils de manière progressive
- Le worktree Git pour l'agent
- Virer immédiatement le système de test d'Angular pour passer par Playwright
- Le tooling (cli d'installation et de reset, injection de DB) qui m'a permis de faire des tests d'intégrations sans forcément m'inquiéter de l'état de la DB ou de la remettre dans un état connu à tout moment et que je peux inclure dans le CI.

### Ce que je ferais autrement :
- Séparation des repositories dès le départ, plus de modularité
- Une archi Git mieux préparée ou de prendre du temps pour retaper l'archi Git en cours de route (je ne l'ai pas fait pour préserver l'historique "as is")
- Possiblement ne pas chercher à m'aligner sur la stack dev à tout prix et partir sur un stack de test
- Tester les concurrents de SquashTM community et Jira. Ils ont posé pas mal de problèmes de reliure et demandent plus de glue que prévu s'il faut les automatiser (ou ont une API très ciblée)
- Ne pas utiliser SonarQube Cloud avec .NET en polyglotte. Leur scanner pose beaucoup de problème quand il n'est pas séparé et le tout était plus facile à gérer avec le community qui permet de sélectionner des sous-dossiers d'un monorepo. Ou couper en multi-repos sinon.