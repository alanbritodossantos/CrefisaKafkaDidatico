# GitHub e commits

O projeto foi preparado para ter commits locais separados por assunto. Para publicar no GitHub, use um repositorio novo.

## Criar repositorio pelo GitHub CLI

Se voce tiver `gh` autenticado:

```powershell
gh repo create crefisa-kafka-didatico --public --source . --remote origin --push
```

## Criar repositorio manualmente

1. Crie um repositorio vazio no GitHub chamado `crefisa-kafka-didatico`.
2. Copie a URL do repositorio.
3. Rode:

```powershell
git remote add origin https://github.com/SEU_USUARIO/crefisa-kafka-didatico.git
git branch -M main
git push -u origin main
```

## Historico sugerido

Os commits foram pensados para contar a historia do projeto:

1. estrutura .NET e Clean Architecture;
2. fluxo Kafka com idempotencia;
3. frontend Angular;
4. Docker Compose e documentacao.
