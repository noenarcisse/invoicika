# Orientation de la stratégie de test

Pour l'ensemble de la stratégie, je vais agir comme un testeur externe, amené à tester l'application selon le modèle "Waterflow" car c'est ce qui est le plus proche de la réalité en venant tester un produit Open-source délivré il y a déjà 2 ans sur Github.

<!-- c'est devenu faux, c'est pas a jour :d voir slide et adapter -->

Avec cette approche, je n'aurai que peu de façons de vérifier la régression et le pesticide paradox, arrivant en fin de cycle sans correction de "l'équipe dev" imaginaire.

La stratégie principale va être axée sur du Risk Base Testing car même s’il n’y a pas de transfert d’argent direct, un service de facturation demande une rigueur absolue pour la justesse des données, maintenir un climat de confiance avec le client. Cela reste aussi un outil de communication qui permet de donner une image sérieuse et professionnelle de l'entreprise auprès des parties externes. <br/>
De plus, une facture va entraîner en réaction un paiement de la part du client.

Le Risk Based Testing permet aussi de mieux cadrer les priorités de la campagne de test dans un délai qui reste relativement court.

## Stratégie principale : RBT
Tests à considérer :
- Arrondis (règle bancaire vs arrondi classique)
- Virgule flottante informatique vs finances
- Idempotence : les mêmes données de facturation doivent toujours donner le même résultat et une facture unique.
- Épuisement des stocks : les produits encodés dans la base de données sont limités. On ne doit jamais pouvoir descendre en négatif et acheter des stocks inexistants.
- Traçabilité : chaque facture doit être immuable une fois émise (contraintes légales dans beaucoup de pays)

<!-- DRAFT : la section qui suit a verifier. mentionner ? -->
- Utilisation de Peppol (obligation B2B, B2G) -> 
- Respect de la norme EN 16931 : Numérotation séquentielle des factures (obligatoire dans plusieurs juridictions, dont la France/Belgique)
- Mentions légales obligatoires sur le document (règles d'arrondis utilisés si nécessaire)
- Race conditions sur les stocks des produits enregistrés
- Conservation et archivage (durée légale) - jusqu'à 10 ans en Belgique pour les indépendants et entreprises (hors immobilier). au moins 2 ans du côté du particulier (assurance de base)

- Facturation en masse (fin de mois, tous les abonnements le même jour) (load test)

### Test basé sur la conformité (Compliance-Based Testing)
À cela doit être ajoutée une seconde stratégie pour vérifier le bon respect légal des factures émises sous la forme d'une liste de validation. <br>
Même si les risques ici ne sont pas à proprement parler des règles métier, il s'agit quand même de risques légaux, obligatoires en fonction des pays où sont émises les factures et pouvant entraîner des amendes pour les clients utilisant l'application.
Les éléments dans cette liste sont liés à des règles fonctionnelles mais ne sont pas jamais optionnels.

L'ensemble des réglementations et la documentation est listé dans le document de Base de Test. Dans le cadre de cette campagne, afin de cadrer et d'avoir un cas d'exemple, je vais m'attarder sur les réglementations en vigueur au niveau de la Belgique et de l'Union européenne.
Pour réellement affiner la stratégie, il sera nécessaire d'adapter cette liste de conformités en fonction des différents pays / régions du monde.

### Test basé sur les exigences
Correctif apporté à la stratégie de RBT.
Au vu de la grande quantité de bugs critiques et afin de permettre de trier au mieux les priorités, l'ordre de tri des TC et bugs critiques sera priorisé selon l'importance des exigences. 
Les exigences clés parmi les critiques seront les features pour un parcours utilisateur E2E de base et les failles de sécurité graves (fuites de données, manques d'autorisations, etc.)

## Stratégies secondaires :
Je compte garder comme stratégie viable et intéressante mais dépendante du temps

### Test basé sur les données (Data-Driven / Boundary Testing)
Cette approche serait à considérer dans le cas de refactoring par l'équipe de développeurs ou des mises à jour d'environnement critiques.
Les données affichées sur une facture doivent être justes. Des sets de données pour tester les fonctionnalités permettront d'accumuler les valeurs de tests et d'intervertir les données régulièrement suite à des modifications.
Dans le cadre de cette campagne, cette approche ne sera pas appliquée.

### Tests exploratoires
Les tests exploratoires ponctuels complémentaires seront exécutés pour chercher des défauts possibles de manière plus créative ou chercher les erreurs possibles basées sur de la documentation légale / métier liée au principe des facturations ou de règles financières possiblement non reprises dans les RM établies au départ.
Ils peuvent permettre l'ajustement ou l'ajout de RM additionnelles si nécessaire.

## Acteurs
- **Employé** : Gère les produits, clients, stock, factures
- **Administrateur** : Mêmes droits que les employés. <br>
A des droits en plus comme modifier des profils des autres admins et employés.<br>
Voient la partie “users”

## Parcours typique par rôle
### Employé
S'inscrit sur la plateforme
Se connecte
Crée, modifie, supprime des clients
Crée, modifie, supprime des factures
Génère la facture en PDF ou envoie la facture par email
Modifie son profil pour changer son mot de passe ou sa photo
### Administrateur
Se connecte
Crée, modifie ou supprime des objets
Crée, modifie, supprime des clients
Crée, modifie, supprime des factures
Génère la facture en PDF ou envoie la facture par email
Gère les autres utilisateurs (rôle, changement d'informations)

## Exigences fonctionnelles

<!-- DRAFT a remettre a jour avec les infos deja dans le squash -->

Les exigences fonctionnelles sont triées par catégories afin de les regrouper de manière logique : Client, Compte, Facturation et Produit
La catégorie "PDF" en scope bonus ne sera exécutée que si les conditions pour le passage en Bonus sont remplies.
"Envoi email" est hors scope dans le cadre de cette campagne et ne sera jamais exécuté. Les exigences qui font partie de cette catégorie sont relevées pour la cohérence ou une seconde campagne de test non prévue ici.

| ID | Exigence |
|---|---|
| CUS01 | Créer, modifier, consulter, supprimer un client |
| ACC01 | Inscription d'un utilisateur |
| ACC02 | Connexion d'un utilisateur |
| ACC03 | Fin de session d'un utilisateur |
| ACC04 | Modification du profil d'un utilisateur |
| ACC05 | Upload d'une photo de profil |
| ACC06 | Authorisations différenciées entre administrateurs et employés |
| ACC07 | Politique de mot de passe |
| ACC08 | Brute force |
| INV01 | Créer une facture (lignes, lignes de groupe, client, TVA) |
| INV02 | Consulter, modifier, lister les factures |
| INV03 | Gérer le statut d'une facture (brouillon, envoyée...) |
| INV04 | Appliquer une TVA à une facture |
| INV05 | Modifier un produit modifie une facture non émise |
| INV06 | Modifier un produit n'affecte pas une facture émise |
| INV07 | Gérer les valeurs de TVA (ajout d'une TVA — TC_INV07_001/002/003) |
| INV08 | Exporter une facture en PDF (scope bonus) |
| PRO01 | Créer et gérer des produits |
| PRO02 | Gestion des stocks des produits (stock mis à jour à l'achat, jamais négatif) |
| PAR01 | Parcours complet d'un administrateur |

## Règles métier : RM
| ID | Nom de la règle métier | Descr |
|---|---|---|
| RM01 | Email valide | Format email et confirmation que l'email peut recevoir des emails |
| RM02 | Format de numéro de téléphone valide | Numéro de téléphone format valide |
| RM03 | TVA valeur limite et légale | TVA valeur limite et légale |
| RM04 | Stocks disponibles avant commande | Produits avec stock de disponibilité, race condition / épuisement |
| RM05 | Idempotence des factures | Idempotence, une facture doit être unique, traçable et reproductible |
| RM06 | Email unique | L'email doit être unique en base de données |
| RM07 | Unicité des ID Utilisateurs/Clients | Un identifiant utilisateur/client est unique |
| RM08 | Facture immuable | Facture émise figée : modification de l'article ou du client sans effet sur elle |
| RM09 | Calcul de la TVA apppliquée | Cohérence des montants : total lignes + groupes = sous-total, sous-total + TVA = total |
| RM10 | Erreur d'arrondi | Erreur d'arrondi entre arrondi bancaire et mathématique |
| RM11 | Quantités en nombres non négatifs et prix en nombre positif | Facture avec quantité ≤ 0 ou prix négatif  |
| RM12 | Intégrité des références | Suppression d’un client ou d’un item référencé par une facture |
| RM13 | Cohérence devise / TVA | Les montants sont exprimés en euros, cohérence devise / TVA |
| RM14 | Validation des inscrits | L'inscription s'effectue par un simple lien, il faut une validation d'un admin avant de laisser un utilisateur modifier des données sur le site / un statut intermédiaire bloqué |
| LEG01 | Directive TVA 2006/112/CE | UE, respect des règles d'une facture B2C |
| LEG02 | norme EN 16931 | UE, respect des règles d'une facture B2B |

<!-- | LEG03 | ? | US ? |
| LEG04 | ? | regles sur le passage d'un produit entre UE et exterieur | -->

## Exigences non fonctionnelles
| ID | Nom de l'exigence | Descr |
|---|---|---|
| DB01 | Les suppressions en DB sur des infos importantes doivent préserver la donnée |
| NF01 | Aucun placeholder ou valeur par défaut dans l'application en production |
| SEC01 | Injections XSS | Les inputs utilisateurs sont affichés dans un dashboard html (sécurité / injection) |
| SEC02 | Autorisation | Un utilisateur ne peut pas accéder ou modifier les infos des autres (IDOR) |
| SEC03 | Autorisation | Contrôle d'accès par rôle sur chaque endpoint |
| SEC04 | Mots de passe | Mots de passe stockés hachés et jamais affichés |
| SEC05 | DoS | Upload d'images : type, taille et contenu contrôlés |
| SEC06 | Injections SQL | Protection contre les injections SQL  |
| SEC07 | CSRF | CSRF |
| SEC08 | Données | Exposition de données sensibles dans les logs ou réponses API  |
| SEC09 | Autorisation | Escalade de privilèges |

# Structure du JIRA et SquashTM
<!-- Relire dans 1 sem 15-10-26 voir si c'est du francais correct et compréhensible ;d -->
Le JIRA sera structuré sur base des "slices" étant donné que l'application et son menu a une forte découpe par tranche (fort ressemblantes à une logique de VSD).
Cela me permettra d'orienter les zones de l'application complètes en incluant aussi bien le frontend, backend, base de données et leur communication en API.
Cela permet de se focaliser sur une tranche plus cadrée et "spécialisée."
Cette découpe rend le planning et la gestion de projet faciles à gérer, modifier, réorganiser, couper dans le pire des cas, si l'échéance approche, avec des morceaux plus digestes sur lesquels travailler.

Le SquashTM et ses règles plus stables concernent l'orientation de la stratégie de test, les exigences fixes, les RM etc.
Ce tableau de bord utilisera des catégories permettant de regrouper les exigences mais ne seront pas forcément liées à l'application qui pourrait bouger suite à des correctifs éventuels ou à l'ordre des sprints dans le JIRA.
