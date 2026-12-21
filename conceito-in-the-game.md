# In the Game — conceito inicial

Data: 21/12/2026
Autor do roteiro: Renan
Status: conceito em definição; teste jogável de estilos entregue em 21/12/2026, aguardando Renan andar nele e escolher entre toon/cel shading (estilo 2) e handpainted (estilo 4)

## Premissa

O jogador vive a rotina de uma pessoa comum: acorda, trabalha, volta para casa, senta no computador e não sabe o que jogar, mesmo com dezenas de lançamentos e uma biblioteca cheia.

Ao navegar por uma página de jogos, vê um anúncio diferente:

> Descubra o mais real dos RPGs: In the Game

Ele compra o jogo, cria seu personagem e, ao apertar Jogar, é sugado pela tela do computador. Do outro lado, acorda no corpo do personagem que acabou de criar.

A ironia central: o RPG mais real não é o mundo de fantasia. É a vida que ele deixou para trás — rotina, cansaço, salário, pouco tempo livre e decisões sem missão clara. Dentro do jogo, pela primeira vez, ele tem objetivo, progresso e recompensa.

## Decisão tomada

- Dentro do jogo: **RPG de ação em terceira pessoa**.
- Combate determinado pela classe; rotina fora do jogo gera bônus e custos para cada jogatina.
- Dormir encerra o dia e consolida os bônus: salva, cura, consolida XP e traz consequências no dia seguinte.
- Engine ainda não fechada; recomendação atual: Godot, pelo custo zero, leveza e arquivos de texto bons para trabalhar com Antigravity.
- Plataforma ainda não fechada; recomendação atual: PC primeiro.

## Abertura jogável proposta

1. **Rotina** — acordar, se arrumar e trabalhar em sequência rápida, com relógio correndo.
2. **Biblioteca infinita** — voltar para casa, abrir a loja/biblioteca falsa e rolar capas de jogos inventados sem conseguir escolher.
3. **O anúncio** — encontrar a página de In the Game, sem avaliações nem gameplay, só a promessa.
4. **Criação de personagem** — nome, aparência, classe e atributos.
5. **Sucção** — apertar Jogar, a tela distorce e o jogador acorda no corpo do personagem.

## Estrutura do RPG de ação

### Câmera e movimento

- Terceira pessoa com câmera orbital atrás do personagem.
- Andar, correr, pular, esquivar e travar mira em inimigo.
- Mundo dividido em zonas contidas ligadas por portais, não um mapa aberto gigante.

### Combate

- Ataque leve em combo, ataque pesado, esquiva com stamina e habilidade especial.
- Três classes iniciais possíveis, escolhidas na criação, no modelo em avaliação de classes clássicas com visual e rotina da vida real:
  - **Guerreiro, o cara da academia** — armadura de colete de treino, cinto de levantamento e espada que lembra barra olímpica; combo, bloqueio e contra-ataque; especial “Última Repetição”; fortalecido por academia, proteína e sono.
  - **Arqueiro, o entregador/motoboy** — capa de chuva, aljava de mochila de entrega e arco de guidão e cabo de freio; tiros rápidos, armadilha e reposicionamento; especial “Entrega Expressa”; fortalecido por corrida, lazer, reflexo descansado e boa alimentação.
  - **Mago, o estudante/programador** — capuz de moletom, cajado de suporte de monitor, caderno de anotações como livro de feitiços e magia de notificação, Wi-Fi e janela de erro; projéteis, área, teleporte curto e controle; especial “Tela Azul”; fortalecido por estudo, leitura e sono.
- Inimigos simples no começo: perseguir, atacar, recuar. Chefão com fases e janela de acerto.
- Itens adquiridos no jogo (armadura e afins) mudam só os atributos, não a roupa/aparência do personagem — decisão de Renan em 21/12/2026 para economizar produção de modelos. Cada classe tem um modelo único fixo: Mago, Guerreiro e Arqueiro, gerados no Tripo a partir de imagens de entrada aprovadas por ele. É o mesmo personagem nas três classes, só muda a roupa (correção dele em 21/12/2026): um cara negro, mesmo rosto, óculos e barba nas três, cabelo igual ao de Renan e ao personagem dos vídeos do Código no Ônibus: liso, disfarçado dos lados, com topete solto, sem coque nem trança; proporções adultas com pernas longas e tênis chunky, no estilo pintado da referência que ele apontou; Guerreiro um pouco mais musculoso, como se o mesmo cara treinasse.

### Progressão com identidade própria

O combate é determinado pela classe escolhida na criação de personagem. A rotina fora do jogo prepara cada jogatina: o que ele faz durante o dia vira bônus, custo e atributo na sessão da noite.

Os atributos da vida real viram sistemas do jogo:

- Cansaço do trabalho → stamina inicial menor, melhora ao descansar.
- Salário → ouro inicial.
- Tempo livre → recurso para treinar, explorar ou descansar.
- Biblioteca cheia → regiões e inimigos inspirados em gêneros de jogo que ele nunca terminou.
- Missões da vida real → missões dentro do jogo com recompensa clara.

### Loop diário proposto

A estrutura é um ciclo de dias, não uma entrada única e definitiva:

1. **Trabalho** — parte fixa do dia; rende dinheiro, mas consome energia e gera estresse.
2. **Escolhas da tarde/noite** — poucos espaços de ação antes de jogar. Exemplos:
   - Academia → força e stamina na jogatina, mas gasta energia.
   - Alimentação boa → vida e regeneração; comida barata economiza dinheiro, mas deixa o personagem pesado.
   - Lazer e amigos → sorte, criatividade e habilidades sociais.
   - Estudo → inteligência e magia.
   - Hora extra → mais dinheiro, menos stamina.
   - Descanso → recuperação, sem bônus ofensivo.
3. **Jogatina** — ele senta no PC, entra no In the Game e joga o RPG de ação com os bônus e custos do dia.
4. **Dormir** — encerra o dia em segundos de tela, não em simulação de oito horas. Consolida XP, cura, salva o jogo, faz o mundo interno reagir e pode trazer sonhos com pistas e glitches da história.
5. **Novo dia** — acorda com as consequências: corpo descansado ou quebrado, trabalho esperando, escolhas novas.

Dormir tem função de jogo, não de realismo literal: é a fronteira entre sessões, o momento de salvar, subir de nível e receber consequências. Virar a noite pode dar mais tempo de jogatina uma vez, mas cobra no dia seguinte com cansaço, erro no trabalho e penalidade de stamina. O realismo está nas decisões e consequências, não na duração das atividades.

### Mundo

A primeira região mistura o bairro do protagonista com vila de RPG:

- Padaria vira taverna.
- Ponto de ônibus vira portal.
- Chefe do trabalho vira chefe de fase.
- Vizinhos viram NPCs com missões.

Regiões seguintes podem parodiar gêneros: fantasia, corrida, terror, tiro, fazenda e jogo de luta — sempre em zonas pequenas e contidas.

### História

Objetivo inicial: descobrir quem fez o anúncio e como voltar para casa.
Conflito emocional: dentro do jogo ele tem propósito; fora, só rotina e indecisão.
Final possível: escolher voltar e mudar a própria vida, ou ficar e virar lenda dentro do jogo.

## Primeira fatia jogável

Meta: 10 a 15 minutos jogáveis que provem o conceito.

- Quarto do protagonista
- PC com biblioteca falsa navegável
- Anúncio e compra de In the Game
- Criação de personagem simples
- Efeito de sucção pela tela
- Vila inicial pequena
- 2 ou 3 NPCs com diálogo
- 1 missão curta de combate
- 1 inimigo comum e 1 mini-chefe

Fora da primeira fatia: mundo aberto, multiplayer, dezenas de classes, crafting complexo, dublagem e regiões de outros gêneros.

## Direção de arte em avaliação

Amostras visuais geradas em 21/12/2026, aguardando escolha de Renan:

- Classes: `media-generation-concept-art-visual-de-tela-de-0-a5bcc9dc-5c5f-4ab7-b14e-91f1d5bbae06.webp`
- Comparativo de estilos 3D: `media-generation-folha-comparativa-de-dire-o-de-0-06799064-ad4c-42bb-a4b1-4bfdc2c07bc3.webp`
- Hub da rotina em pixel art: `media-generation-cena-em-pixel-art-detalhada-de-0-f3360e89-7503-42f8-8521-8616404c2227.webp`

Opções 3D para o mundo dentro do jogo, todas viáveis no Godot:

1. **Low poly** — poucos polígonos, cores chapadas, produção mais rápida e leve; risco de parecer genérico se a paleta e as silhuetas não forem fortes.
2. **Toon / cel shading** — contorno, sombra em faixas e cores vivas; leitura excelente em combate e identidade forte; exige shader e disciplina de paleta.
3. **Retrô PS1** — texturas pixeladas, névoa e tremor de vértices; barato e nostálgico, mas pode limitar a leitura do combate e afastar quem não tem nostalgia.
4. **Handpainted** — texturas pintadas à mão e luz quente; o mais bonito e o mais caro de produzir com consistência.

Teste jogável entregue em 21/12/2026: Mago e mundo genérico alternando entre estilo 2 toon/cel shading e estilo 4 handpainted com teclas 1/2, mundo inteiro mudando junto. Feito com Godot 4.8 e Blender 5.3.1 baixados e conferidos por checksum, sem apagar Godot 4.7.2/Blender 4.5.18 antigos. Entregáveis: `InTheGame-TesteEstilos-Windows.zip`, `InTheGame-TesteEstilos-Projeto.zip`, `captura-estilo2-toon.png` e `captura-estilo4-handpainted.png`. Aguardando Renan andar no teste e escolher o estilo.

Proposta de Renan em avaliação: a parte da rotina — trabalho, academia, lazer, alimentação, estudo, dormir e jogar — acontece num hub em **pixel art**, como um apartamento isométrico com pontos interativos. Ao sentar no PC e entrar no In the Game, o mundo vira **3D**. O contraste reforça a premissa: a vida real é plana e repetitiva; dentro do jogo, ele ganha corpo, câmera e liberdade.

Referência visual trazida por Renan em 21/12/2026: Reel de @nottodayrender com Darwin em NPR handpainted. Regra dele: nada sem definição parecendo boneco de massinha; quer esse nível de definição. Leitura da referência: malha low-poly intencional com planos deliberados, proporções caricatas e silhueta forte, detalhe desenhado na textura handpainted (dobras, costuras, canelado, desgaste, blush, dentes), sombras pintadas com forma dura e mudança de matiz, contorno marrom seletivo, paleta quente e acessórios grandes e legíveis. O detalhe vem da pintura e do desenho, não de subdivisão lisa nem de microgeometria.

## Riscos e cuidados

- Escopo: RPG de ação cresce rápido. Zonas contidas e uma mecânica forte por vez.
- Animação: personagem em terceira pessoa exige idle, andar, correr, atacar, esquivar, apanhar e morrer bem feitos.
- Assets: manter direção de arte estilizada e consistente; nada de misturar pacotes com estilos diferentes.
- Humor: paródia de gêneros e da biblioteca cheia, sem copiar marcas, capas ou personagens reais.

## Próximas decisões

1. Estilo de arte do mundo 3D: toon/cel shading (2), handpainted (4) ou mistura, depois de andar no teste jogável.
2. Fechar ou ajustar as classes da terceira via (clássicas com visual/rotina da vida real) — amostra visual entregue, decisão dele pendente.
3. Hub da rotina em pixel art: confirmar a proposta dele e como as escolhas do dia aparecem nele.
4. Primeira região: bairro misturado com vila de RPG ou fantasia clássica.
5. Tom: comédia, drama ou mistura dos dois.
6. Plataforma e engine: ainda não fechadas por ele (recomendação de Jorge: Godot, PC primeiro).

## Personagem e classes — imagens aprovadas em 21/12/2026

Protagonista único (mesmo cara nas três classes, traços baseados em Renan: negro, cabelo liso disfarçado com topete, barba cheia, óculos, brinco de ponto), roupa do dia a dia mesclada com elementos de RPG. Imagens de entrada aprovadas por Renan para geração no Tripo H2.5 (40 créditos cada, 120 no total, saldo 660 → 540):
- Mago: `entrada-mago.png`
- Guerreiro: `entrada-guerreiro.png`
- Arqueiro: `entrada-arqueiro.png`

## Modelos Tripo — estado em 21/12/2026
Gerados no H2.5 (120 créditos, saldo 540), GLBs originais com backup verificado por hash em `modelos-tripo/backup-modelos-tripo-originais.zip`. Acabamento v1 em `modelos-tripo/acabados/` só repintura 4K + material fosco, geometria intacta (338k/362k/434k tris) — Renan mandou não perder qualidade e não gerar versão leve por enquanto: quer ver os modelos originais se comportando no teste jogável. Rosto/óculos borrados são o ponto fraco; Renan confirmou que precisa mexer nos rostos.
- Renan testou o jogável em 21/12: gostou dos modelos, movimentação horrível. Decisão dele: nova pipeline — modelo em branco autoral no Blender (forma limpa, cabeça refeita do zero pela arte aprovada, topologia para animar), pintura NPR do zero no Blender, rig junto. Tripo fora dessa etapa (não refina geometria de modelo enviado; retextura perde identidade). Piloto: Mago em branco para aprovação de forma antes de pintura e das outras classes.
- Regra visual reforçada por Renan em 21/12: nada muito redondo e nada chibi (ele corrigiu "chique" para "chibi") — volume redondo liso parece massinha e não parece modelo do Tripo. Alvo: planos e facetas deliberados, cortes planos e chanfros definidos, leitura de plano em cada volume, sem virar quadrado.
- Refino v2 do Mago em branco entregue em 21/12 (`modelo-branco/mago-branco-v2.blend`/`.glb`, `comparativo-mago-v2.png`): largura/altura 0,476 contra 0,47 do Tripo, 179 peças limpas, ~40 mil triângulos; rosto em clay ainda não é o Renan. Aguardando decisão dele: aprovar a forma e pintar NPR do zero, ou escultura dedicada só na cabeça antes de pintar.
