---
name: unity-mcp
description: "Work inside the open Unity Editor of this project through the official Unity MCP (unity CLI + com.unity.pipeline): inspect scenes, place and scale objects, run Play Mode, read Console errors and capture screenshots as proof. Use whenever a task touches a scene, prefab, material, animation or anything visual in In the Game, and before claiming any Unity change is done."
---

# Unity MCP — uso neste projeto

Setup vigente (24/12/2026): Unity 6.7 LTS (6000.7.1f1), URP, projeto em
`E:\InTheGame`, pacote `com.unity.pipeline` 1.2.0 e MCP oficial `unity`
configurado no Antigravity e no Codex apontando para esse projeto.

## Pré-condições
- O Editor da Unity precisa estar aberto com o InTheGame carregado — é nele
  que o MCP conecta. Hub aberto não basta.
- Se o servidor `unity` não responder, conferir nesta ordem: Editor aberto
  com o projeto certo → `unity mcp configure --list` mostrando antigravity e
  codex configurados → reabrir o Antigravity. Não reinstalar nada nem trocar
  de MCP sem aval do dono.

## Regras de trabalho no Editor
1. Nunca programar cego: depois de mudar cena/prefab/material/animação,
   rodar Play Mode, ler o Console e capturar screenshot na cena antes de
   declarar pronto. Erro no Console é parte da entrega, não detalhe.
2. Escala se mede, não se estima: protagonista mede 1,75–1,80 m; conferir
   com CharacterController/cápsula e screenshot ao lado de porta/casa. Se o
   mundo estiver desproporcional, registrar e esperar decisão do dono — não
   encolher o cenário por conta própria.
3. Cena e prefab são texto (Force Text + Visible Meta Files): todo asset
   novo entra com o `.meta` junto no commit. Nunca apagar `.meta` de asset
   aprovado.
4. Asset aprovado não se sobrescreve: variação entra como arquivo novo e só
   substitui o vigente com aval do dono e print comparando.
5. Regra Zero vale no Editor: um agente por cena de cada vez. Terminou,
   salva a cena, commita, handoff — só então outro agente abre a mesma cena.
6. Animação se prova em movimento: vídeo curto de idle/andar/correr/ataque,
   não só screenshot parado. Conjurar é calmo, sem girar o corpo, virada
   tranquila de tronco com o cajado apontando no fim.

## O que não fazer
- Não instalar pacote (Cinemachine, glTFast etc.) sem aval, mesmo que
  "facilite" — registrar a necessidade no handoff.
- Não usar HDRP, não trocar render pipeline, não mudar ProjectSettings sem
  aval.
- Não afirmar que conferiu visual sem abrir a cena e olhar o screenshot.
