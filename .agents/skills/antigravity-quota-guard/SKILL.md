---
name: antigravity-quota-guard
description: "Protect the Google AI Pro / Antigravity quota while building this game: route each task to the cheapest model that can do it, batch approvals, avoid parallel swarms by default, stop at checkpoints, and warn before any task likely to eat a large share of the weekly quota. Use at the start of every work session and before any large, long or multi-agent task."
---

# Antigravity Quota Guard

Skill nova, criada para este projeto (2026-12-21). Ela não aumenta a cota nem a
inteligência do modelo: impede desperdício.

## Antes de começar qualquer tarefa

1. Classifique a tarefa: simples (renomear, ajustar constante, texto, leitura),
   média (uma cena, um script, um bug reproduzível) ou difícil (arquitetura,
   sistema novo, visual que precisa de julgamento, bug sem causa).
2. Modelo mais barato que resolve: simples no modelo rápido/econômico; média no
   intermediário; difícil só então no modelo forte (Carbon/Claude). Não use o
   modelo forte para tarefa simples "por garantia".
3. Se a tarefa parece grande, quebre em marcos pequenos com ponto de parada e
   mostre o plano antes de executar. Um marco por vez, com aprovação agrupada:
   nada de pedir ok item a item dentro de um lote já aprovado.

## Regras durante o trabalho

- Nada de agentes paralelos (`/swarm` ou equivalente) por padrão. Paralelismo só
  com aval explícito e tarefas realmente independentes, porque cada agente
  relê contexto e multiplica o gasto.
- Não reler o projeto inteiro a cada tarefa. Ler `ESTADO.md` e `DECISOES.md`,
  depois só os arquivos que a tarefa toca (ver skill `memory-curator`,
  seção de context engineering).
- Não gerar lote de assets, cenas ou variações sem piloto aprovado antes.
  Refazer lote errado é o gasto mais caro que existe.
- Escopo fechado antes de construir (skill `grill-me`) e código mínimo
  (skill `ponytail`): fazer a coisa errada inteira custa mais que qualquer
  economia de tokens.
- Se uma tentativa falhar duas vezes do mesmo jeito, pare e reporte em vez de
  tentar uma terceira variação no escuro.

## Avisos obrigatórios

- Antes de tarefa que pode consumir uma fatia grande da cota semanal, avise o
  dono com a estimativa e espere o aval. Sem estimativa confiável, diga isso
  em vez de inventar número.
- Ao terminar cada tarefa, reporte quanto de cota foi gasto, se a plataforma
  mostrar; se não mostrar, diga que não é mensurável por tarefa em vez de
  chutar.
- Se a cota estiver perto do fim, proponha encerrar no próximo marco limpo
  (commit feito, `ESTADO.md` atualizado) em vez de começar sistema novo.

## Fechamento de sessão

1. Commit pequeno e descritivo do que foi feito.
2. Atualizar `ESTADO.md`: o que funciona, o que está quebrado, próximo passo.
3. Registrar em `DECISOES.md` qualquer decisão com o porquê, para a próxima
   sessão não gastar cota redescobrindo.
