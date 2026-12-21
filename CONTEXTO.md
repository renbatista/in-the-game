# In the Game (Projeto Sem Nome) — documento de contexto único

Criado em 21/12/2026 a pedido de Renan, aplicando o método do vídeo “O Jeito CERTO de Criar JOGOS com IA”: esboço antes de produzir, segundo cérebro de contexto em arquivos .md interligados, testes de regressão, protótipo jogável antes de asset final e polimento clique por clique sem pressa.

Este é o arquivo que Jorge e Antigravity leem antes de qualquer tarefa no projeto. Conceito completo em [[conceito-in-the-game]].

## Esboço fechado

- **Gênero:** RPG de ação em terceira pessoa dentro do jogo; rotina da vida real fora dele.
- **Premissa:** pessoa comum, biblioteca cheia e indecisão, compra In the Game, cria personagem e é sugada pela tela do PC. Ironia: o RPG mais real é a vida que ficou para trás.
- **Loop:** trabalho → escolhas do dia (academia, alimentação, lazer, estudo, hora extra, descanso) gerando bônus e custos → jogatina à noite com esses bônus → dormir consolida XP, cura, salva e traz consequências → novo dia.
- **Câmera:** terceira pessoa orbital atrás do personagem; andar, correr, pular, esquivar, travar mira.
- **Combate por classe:** ataque leve em combo, pesado, esquiva com stamina, especial. Classes são o mesmo cara (traços de Renan) com roupas diferentes: Mago estudante/programador, Guerreiro da academia, Arqueiro entregador. Itens mudam só atributos, nunca a roupa.
- **Mundo:** zonas contidas ligadas por portais, primeira região bairro misturado com vila de RPG. Nada de mapa aberto gigante.
- **Arte:** NPR handpainted detalhado, planos e facetas deliberados, nada redondo liso, nada chibi, nada massinha. Detalhe vem da pintura. Paleta do Mago: azul e roxo. Hub da rotina em pixel art é proposta em avaliação.
- **Engine/plataforma:** recomendação Godot, PC primeiro; decisão final de Renan pendente.
- **Online/offline:** offline, jogador único.

## Método de trabalho (do vídeo, adaptado)

1. **Segundo cérebro:** contexto em `contexto/` com arquivos .md por tópico, interligados com [[links]]. Quem trabalha no projeto lê o índice antes e registra decisão, bug e estado ao terminar. Obsidian é opcional, só visualização dessa mesma pasta no PC.
2. **Testes de regressão:** todo bug corrigido vira registro em `contexto/bugs/` (o que fazia, causa, correção) e teste automatizado em `projeto/testes/` quando der. Nenhuma entrega fecha com teste vermelho. Corrigir um bug não pode criar outros cinco.
3. **Protótipo antes de asset final:** validar o loop com formas simples antes de pintar personagem. Primeira fatia: quarto, PC com biblioteca falsa, anúncio, criação simples, sucção, vila pequena, 2–3 NPCs, 1 missão, 1 inimigo e 1 mini-chefe, 10–15 minutos.
4. **Pasta organizada por tipo:** `projeto/personagens`, `cenarios`, `sons`, `interface`, `scripts`, `testes`. Asset novo entra na pasta certa com nome claro, nada solto na raiz.
5. **Asset com origem registrada:** gerado por IA a partir de imagem de uma posição só, ou baixado com licença e crédito anotados em `contexto/decisoes/`. Nada de pacote com estilo misturado.
6. **Polimento sem pressa:** testar cada clique e cada caminho do jogador antes de chamar de pronto. Prévia para Renan julgar antes de refazer o todo; aprovação agrupada, não item a item.
7. **Cota transparente:** gasto de crédito/cota conferido no botão antes e reportado depois de cada tarefa.

## Estado atual (21/12/2026)

- Conceito, loop, classes e direção de arte definidos; teste jogável de estilos entregue.
- Personagem: imagem branca do Mago aprovada como forma perfeita; Hunyuan3D gerou malha fechada fiel a partir dela, gratuita, sem textura. Pintura NPR azul/roxo em andamento no Blender, rosto sem feições por pedido de Renan, mão com dedos parcialmente fundidos é limite conhecido da forma.
- Tripo fora da etapa de forma/pintura: retextura perde identidade e malha fragmentada prejudica rig.
- Próximas decisões de Renan: estilo final do mundo 3D, hub pixel art, primeira região, tom, engine/plataforma.

## Índice do contexto

- [[conceito-in-the-game]] — conceito completo e histórico de decisões
- `contexto/estado/` — estado atual por frente, atualizado a cada entrega
- `contexto/decisoes/` — decisão tomada, motivo e data
- `contexto/bugs/` — bug, causa, correção e teste que o cobre
- `contexto/features/` — uma feature por arquivo, com critério de pronto
