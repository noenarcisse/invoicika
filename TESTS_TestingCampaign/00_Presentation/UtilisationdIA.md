# **Utilisation d'IA**

L'utilisation de l'IA dans le cadre de ce projet a majoritairement servi à ping-pong des idées (dans l'optique de "parler à un canard") et pour de l'agentique.
Elle a parfois été utilisée pour étendre des idées plus loin (propositions de Règles Métier non considérées ou possiblement oubliées, amener des siggestions d'exigences additionnelles etc.).

Les LLM ont aussi permis de faire de la recherche étendue (c'est Claude qui a retrouvé Shouldly sur base d'un exemple de syntaxe que j'avais vu en passant quelque part ; proposition de Nsubstitute comme alternative à Moq).
Claude a aussi proposé Testcontainer pour les tests de base de données lorsque je l'ai interrogé sur les outils classiquement mis en place avec ma stack.

Pour la partie agentique, les instructions pour Devin étaient toujours ciblées avec un dossier "examples" dans lequel je donnais des codes externes déjà préparés à imiter pour lui servir de template ou il avait pour instructions d'aller lire des tests déjà écrits à la main et d'étendre mes tests vers des cas que je lui demandais de produire.

L'agent travaillait en parallèle dans son worktree pour faire des suites de tests sur base de productions préparées de mon coté comme base.
Son second rôle a été de servir de developpeur pour corriger les bugs ou réécrire du code en suivant les tests (dans l'esprit du TDD ; qui prennent en compte des règles métier plus précises). L'ensemble des écritures de codes sont générées par lui et je n'avais un rôle que vis à vis de décision d'architecture ou de validation (validation des commandes, relectures rapides du code rebuild du docker et merge de ses branches).


Sinon les cas d'usages classiques pour travailler incluent:
- Génération de quelques dataset (pour injection en base de données)
- Review de code statique occasionnel (pour mon CLI)
- Accélérateur d'écriture et refacto (Windsurf / Intellisense de Visual Studio, snippets de VScode)

LLM:
- Claude (Sonnet & Haiku)
- Gemini (Flash)

Agent :
- Devin

Autocomplete :
- DevinDesktop (Windsurf)

