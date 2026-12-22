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

## Estado atual (22/12/2026)

- Conceito, loop, classes e direção de arte definidos; teste jogável de estilos entregue.
- **Corpo base novo do Mago:** branco, simétrico, sem capa e sem acessórios, gerado no Tripo a partir de imagem de entrada perfeitamente simétrica (asset `f18d6072-23ee-42da-b55b-6d437030e1b5`). Rig do Mixamo aprovado andando, distorção máxima de 1,54% no pior quadro. Dedos completos transplantados do AccuRIG (o Mixamo só trouxe o indicador); esqueleto final com **65 ossos**, personagem com **1,90 m**, pés no chão. Arquivos: `comparativo-image3d/mago-mixamo-dedos.glb` e `.fbx`.
- **Cabeça com rosto modelado:** branca, gerada no Tripo (asset `2e074ba3-3d29-459d-9e61-67653e5b7c27`), com óculos retangular vazado, nariz, lábios, barba e orelhas em geometria; olhos como pálpebras fechadas, brinco não sobreviveu. Em limpeza e encaixe no corpo (hastes do óculos, base do pescoço, escala no osso Head).
- **Capa e acessórios entram depois**, como peças separadas presas aos ossos certos — nunca fundidos na malha do corpo.
- **Pintura azul/roxa ainda por fazer** nesse corpo novo: gerar branco e pintar depois com referência é a regra (ver erros abaixo).
- **v5 anterior segue como referência visual aprovada** até a troca oficial de base: forma Hunyuan3D, pintura 3D Valley azul/roxa, rig Meshy corrigido v2–v5, arquivo `comparativo-image3d/mago-rig-meshy-v5.glb`, executável de teste entregue e aguardando retorno de Renan de casa (FPS e sensação do andar).
- **Saldos Tripo:** 435 créditos, 8 exportações gratuitas restantes. Gasto só com aval de Renan e teto conferido no botão antes de gerar.
- Próximas decisões de Renan: troca oficial de base, pintura do corpo novo, estilo final do mundo 3D, hub pixel art, primeira região, tom, engine/plataforma.

## Erros que já cometemos — não repetir

Esta seção existe porque Renan pediu, em 22/12/2026, frisar bem os erros para não serem cometidos novamente. Cada erro tem causa e regra. Quem trabalhar no projeto lê esta seção antes de gerar modelo, rigar, pintar ou gastar crédito.

1. **Capa fundida unindo braços ao tronco.** O modelo com capa curta fundida na malha fez o Mixamo recusar o rig **4 vezes**, mesmo em T-pose e com marcadores certos: a capa unia braços e tronco numa silhueta só e confundia o auto-rigger. **Regra: corpo para rig nasce limpo, simétrico, sem capa nem acessório fundido. Capa e acessório são peças separadas, vestidas depois sobre o corpo rigado.**
2. **Assimetria na imagem de entrada.** Pés virados para fora e proteção num antebraço só quebram o rig e a deformação dos dois lados. **Regra: imagem de entrada perfeitamente simétrica, espelhada, pés retos e paralelos, braços no mesmo ângulo e altura, nenhum acessório de um lado só.**
3. **Acessório fundido na malha.** Grimório, poções e bolsas fundidos ao corpo viraram uma prancha atravessando a coxa no andar. **Regra: acessório é peça separada presa ao osso (quadril, mão, cabeça), nunca fundido na malha; assim ele acompanha o corpo sem deformar.**
4. **Textura do Tripo borrada.** Rosto e óculos saíram borrados na geração com textura, e retextura perde identidade. **Regra: gerar branco, sem textura, conferir a geometria, e pintar depois com imagem de referência (3D Valley/Blender). Rosto é onde o borrão mais aparece.**
5. **Export do Tripo no plano gratuito sai sem esqueleto.** Rig feito dentro do Tripo não sai no arquivo; export com esqueleto é só para assinante. **Regra: esqueleto exportável vem de Mixamo, AccuRIG ou Meshy. Não gastar crédito rigando dentro do Tripo esperando exportar.**
6. **Login trocado de método sem autorização.** Jorge repetiu o erro de deixar login escorregar para outro navegador/método (Google/nuvem) em vez do combinado. **Regra: login de Renan é por código enviado ao e-mail dele, pelo navegador dele. Exceção só com autorização específica dele, por serviço. Se o navegador cair, parar e contar — sem trocar de método por conta própria.**
7. **Afirmar "conferi" sem conferir.** Já houve "conferido" sem olhar item a item: visual, foto real, marcador de rig, arquivo salvo que era placeholder. **Regra: checklist visível, item a item, antes de afirmar que conferiu. Arquivo salvo não é foto conferida; nome de produto não é produto.**
8. **Massinha e quadrado.** Modelo redondo, liso ou chibi parece boneco de massinha; quadrado/boxy também foi reprovado. **Regra: planos e facetas deliberados, proporção adulta, silhueta orgânica definida, detalhe vindo da pintura handpainted — nada muito redondo, nada chibi, nada quadrado.**
9. **Crédito queimado em protótipo exploratório.** Já houve gasto de crédito/cota em teste sem aval, que era dinheiro de Renan. **Regra: teto de créditos conferido no botão antes de gerar, gasto só com aval explícito dele, saldo reportado antes e depois. Protótipo exploratório não queima cota.**
10. **Misturar projetos.** In the Game já foi confundido com o TecnoRex, que é outro jogo, para outra pessoa, com outras regras. **Regra: projetos separados; contexto, premissa e decisão de um não vazam para o outro. Na dúvida, perguntar de qual projeto é antes de produzir.**

## Índice do contexto

- [[conceito-in-the-game]] — conceito completo e histórico de decisões
- `contexto/estado/` — estado atual por frente, atualizado a cada entrega
- `contexto/decisoes/` — decisão tomada, motivo e data
- `contexto/bugs/` — bug, causa, correção e teste que o cobre
- `contexto/features/` — uma feature por arquivo, com critério de pronto
