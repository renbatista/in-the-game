# In the Game — esquema de migração Godot → Unity (Antigravity, Codex e Jorge)

Documento de trabalho criado a pedido de Renan na noite de 23/12/2026.
Ele serve de base para o novo `AGENTS.md` do repositório e traz os prompts
de entrada prontos para colar em cada agente.

## 1. Decisão e motivo

- Renan decidiu migrar os esforços do **In the Game** para a **Unity** e
  esquecer o Godot neste projeto.
- Motivo declarado por ele: nível da engine e **mercado de trabalho**
  (C#/Unity pesam para a carreira dele em ADS). Isso pesa mais que a
  conveniência de continuar no Godot.
- O teto da Unity Personal (grátis até US$ 200 mil de receita e
  financiamento nos últimos 12 meses; taxa por instalação cancelada) ele
  conhece e aceita: se um dia chegar lá, tudo bem.
- Material da engine anterior é excluído por ordem dele (executáveis e
  projetos), mantendo só os assets gerados no Colab em 23/12/2026, exceto o
  personagem principal, que será refeito de outra forma.
- Projetos separados não são mencionados nem misturados a este.
- O incômodo central que motivou a conversa continua valendo em qualquer
  engine: **fidelidade imagem → asset 3D**, principalmente a **capa**.
  Trocar de engine não conserta modelo fundido gerado por IA; a Unity entra
  com vantagem no Cloth depois que a capa for peça separada e bem rigada.

## 2. O jogo (escopo vigente, não reabrir sem Renan)

- RPG de ação em **terceira pessoa**, combate determinado pela classe
  (Guerreiro academia, Arqueiro entregador, Mago programador; mesmo
  protagonista negro nas três, só muda roupa/atributos; item muda atributo,
  não a roupa).
- Introdução no mundo real: só a cena POV (abre os olhos no teto, senta na
  cama, suspira, diálogos/expressões) até ser sugado pela tela do PC.
  Sem point-and-click, sem visual novel, sem loop de rotina/relógio/energia.
- Vila do Forno Alto e missão "A cesta do Capitão" como conteúdo de
  referência da primeira área jogável.
- Identidade do protagonista: cabelo liso preto com degradê nas laterais e
  topete solto, sem coque, sem trança, sem cabelo enrolado; óculos e barba
  curta.
- Estilo **sem handpainted**. Opções que Renan achou boas nas artes de
  23/12/2026: **2) toon/cel shading** e **3) low poly facetado** (híbrido
  facetado leve + sombreamento toon é candidato). Decisão final só vendo o
  piloto rodando. Nada quadrado, nada massinha, nada chibi.
- Renan quer comercializar no futuro: licença comercial de asset/ferramenta
  importa desde já. Nada de gastar crédito, assinar ou comprar asset sem
  aval dele. Limite gratuito não se contorna com outro e-mail/IP.

## 3. Divisão de papéis

| Quem | Papel | Faz | Não faz |
|---|---|---|---|
| **Renan** | Dono do projeto | Aprova escopo, esboço, estilo e gasto; testa no Windows; cola prompts; palavra final | — |
| **Gemini (Antigravity)** | Arquiteto principal | Arquitetura Unity/C#, contratos entre sistemas, base do projeto, física/câmera/shader URP, corrige bug que resistiu a 2 tentativas | Conteúdo em volume; mudar escopo/estilo sem aval |
| **Codex (gratuito)** | Executor de tarefa fechada | Tarefa única e bem delimitada dentro dos contratos: script isolado, conversão, teste, correção pontual | Arquitetura; mudar assinatura/contrato; cena que outro agente está editando |
| **Jorge (Muse)** | Contexto, conteúdo e QA visual | CONTEXTO.md/segundo cérebro, dados/JSON, posicionamento de props, pipeline de assets (Blender/otimização), rodar e capturar prints/vídeo, conferir fidelidade item a item, reportar cota | Arquitetura sem combinar; afirmar que conferiu sem abrir/inspecionar |

- Claude Code segue fora até haver plano pago.
- **Regra Zero:** nunca dois agentes editando a mesma cena ou o mesmo
  arquivo ao mesmo tempo. Branch única: `main`. Código só no Git; Drive é
  acervo de mídia.
- Ordem de bastão: quem termina commita, Renan dá `git pull` na pasta dele,
  só então o próximo agente começa. Handoff no template da seção 9 a cada
  passagem.
- **Regra de cota:** tarefas em lote em vez de pingado; modelo leve para
  tarefa mecânica, modelo forte para arquitetura; Jorge reporta quanto da
  cota do Google AI Pro foi gasto ao fim de cada tarefa com Antigravity.

## 4. Ambiente e projeto Unity

- **Unity Hub + Unity 6.7 LTS** (linha de suporte longo) no PC de Renan,
  conta **Unity Personal** gratuita. Instalação e login só com aval dele,
  no PC/navegador dele. Login dele: código no e-mail dele; se cair, parar e
  avisar, sem trocar de navegador nem mudar o método por conta própria.
- Template **URP** (Universal Render Pipeline). Nada de HDRP por enquanto.
- Projeto Unity em pasta própria do repositório `renbatista/in-the-game`
  (ex.: `unity/`), Clone de Renan em `E:\InTheGame`.
- Configurações obrigatórias do projeto:
  - Version Control: **Visible Meta Files**; Asset Serialization:
    **Force Text** (cenas e prefabs em texto, comparáveis no Git).
  - `.gitignore` padrão Unity; avaliar **Git LFS** para modelos/texturas
    grandes antes do primeiro commit pesado.
  - Input System novo; Cinemachine para câmera em terceira pessoa.
  - Pacote **glTFast** para importar GLB, ou conversão GLB → FBX no Blender
    quando o asset tiver rig/animação (decidir por asset e registrar).
- Todo agente abre a pasta do repositório como projeto/workspace (não
  conversa avulsa), para enxergar `AGENTS.md` e `CONTEXTO.md`.

## 5. Padrões de código C#

- Um script por responsabilidade; nomes em inglês no código, comentários e
  documentação em português.
- Nada de `FindObjectOfType`/`GameObject.Find` em caminho quente; referências
  por Inspector ou injeção explícita conforme contrato do arquiteto.
- Sem singleton novo sem o arquiteto aprovar; eventos/contratos definidos
  antes da implementação.
- Valores de gameplay em ScriptableObject ou JSON de dados, não hardcoded
  espalhado.
- Todo bug corrigido ganha teste de regressão (EditMode/PlayMode quando
  couber) e entrada no segundo cérebro (`contexto/`): erro, causa, correção.
- Commit pequeno e descritivo, prefixo por papel: `arch:` (Gemini),
  `feat:`/`content:` (Jorge), `task:` (Codex), `pipeline:` (assets/dados).

## 6. Pipeline de assets e fidelidade (regra dura)

A imagem gerada é **conceito**, não promessa de modelo. Fidelidade se
constrói assim, nesta ordem, um passo de cada vez mostrando a Renan:

1. **Folha de referência aprovada** (frente, costas, perfil) no estilo
   escolhido, com identidade conferida item a item.
2. **Corpo limpo** sem capa e sem acessórios do cinto, proporção adulta,
   pose adequada para rig (braços afastados do tronco, dedos, pés retos).
3. **Rig** (Mixamo/Humanoid ou Blender) com pesos conferidos em idle,
   andar, correr e ataque antes de vestir qualquer peça.
4. **Capa separada**, modelada no Blender sobre o corpo já rigado, malha
   própria com skin, gola presa aos ombros; na Unity, **Cloth** sobre a
   malha com restrições pintadas (gola fixa, liberdade crescente até a
   barra) e cápsulas de colisão no tronco/pernas. Nada de capa fundida ao
   corpo, nada de capa seguindo braço.
5. **Grimório, poções, pergaminhos e chaves** como peças rígidas separadas,
   presas ao osso do quadril/cinto; poção pode ter balanço leve e limitado.
   Ao usar o grimório, troca a peça do cinto pela peça na mão.
6. **QA visual obrigatório:** captura no mesmo ângulo da arte de conceito,
   lado a lado, mais vídeo curto de idle/andar/correr/ataque. Jorge confere
   cada item (cabelo, óculos, barba, capa, cinto, mãos, pés) antes de dizer
   que conferiu. Sem foto/modelo real conferido, não sai entrega.
7. **Licença registrada** de cada asset/ferramenta antes de entrar no jogo
   (Tripo Free não é comercial; Hunyuan é restritivo; conferir Mixamo,
   AccuRIG, Supavoxel e cada modelo do Colab/TRELLIS.2).

## 7. Fases da migração

### Fase 0 — Portões antes de começar
- [ ] Veredito do modelo da Supavoxel (prioridade atual): serve como
  personagem hoje, serve com ajustes ou não serve. O piloto usa esse
  resultado; não gerar personagem novo antes.
- [ ] Aval de Renan para instalar Unity Hub/Editor e entrar na conta Unity.
- [ ] Novo `AGENTS.md` (a partir deste esquema) aprovado e na `main`.

### Fase 1 — Fundação (Gemini arquiteta, Jorge confere)
- Projeto URP criado, configurações da seção 4, estrutura de pastas,
  `.gitignore`/LFS, cena vazia de teste abrindo sem erro.
- Contratos escritos: controle do jogador, câmera, animação, interação,
  dados de mapa/missão. Nada de gameplay ainda.

### Fase 2 — Piloto jogável mínimo (prova antes do lote)
- Rua curta com 2–3 casas existentes importadas, chão e colisão.
- Protagonista andando e correndo, câmera orbital com **zoom no scroll**
  (referência do Godot: padrão 8,5 m, limites 3–16 m, suavizado).
- Capa separada com Cloth; grimório e poções rígidos no cinto.
- Shader toon e/ou facetado aplicado para Renan decidir o estilo vendo.
- **Aceite:** vídeo do piloto + captura lado a lado com a arte de conceito;
  Renan aprova fidelidade, capa e estilo, ou manda ajustar. Sem esse aval,
  não se reconstrói a vila nem se gera lote de assets.

### Fase 3 — Vila e missão
- Reconstruir a Vila do Forno Alto (mapa em JSON reaproveitado como desenho;
  construtor reescrito em C#) e a missão "A cesta do Capitão".
- Inimigo comum Entregador Apressado; chefe Capitão da Quadra.

### Fase 4 — Lote de assets
- Só com referências aprovadas antes e salvando cada resultado na hora.
  Lista candidata anterior (15 itens) é revalidada no estilo novo antes de
  qualquer geração; personagem depende do veredito da Supavoxel.

## 8. O que atravessa e o que é refeito

**Atravessa:** conceito/escopo/design, artes de referência, modelos 3D
existentes (casas TRELLIS.2, personagens, props), desenho da vila em JSON,
repositório e método de trabalho.

**É refeito:** cenas/prefabs/iluminação/materiais URP, scripts em C#,
Animator e retarget, shader, capa com Cloth, `AGENTS.md` e contratos.

## 9. Template de handoff (toda passagem de bastão)

```text
HANDOFF — In the Game (Unity)
De: <agente>  Para: <agente>  Data: <aaaa-mm-dd>
Commit: <hash>  Branch: main
O que foi feito:
Arquivos tocados:
Como testar (passos exatos):
Evidência (print/vídeo/log):
Pendências e riscos:
Próxima tarefa sugerida (uma só):
Cota gasta nesta tarefa (se Antigravity):
```

## 10. Prompts de entrada prontos para colar

### 10.1 Gemini no Antigravity (arquiteto)

```text
Você é o arquiteto principal do jogo In the Game, agora migrando do Godot
para a Unity por decisão do dono do projeto, Renan (motivo: nível da engine
e mercado de trabalho em C#/Unity). Abra a pasta do repositório
renbatista/in-the-game como workspace e leia AGENTS.md, CONTEXTO.md e
ESQUEMA-MIGRACAO-UNITY-AGENTES.md antes de qualquer código.

Seu papel: arquitetura Unity/C#, contratos entre sistemas, base do projeto
URP, física, câmera e shader. Você não faz conteúdo em volume e não muda
escopo nem estilo sem aval do Renan. Regra Zero: nunca edite cena ou arquivo
que outro agente esteja editando; branch única main; commit com prefixo
arch: e handoff no template do esquema ao terminar.

Primeira tarefa (Fase 1, fundação): confirme as configurações do projeto
(Unity 6.7 LTS, URP, Visible Meta Files, Force Text, Input System,
Cinemachine, glTFast) e escreva os contratos de controle do jogador, câmera
orbital com zoom no scroll, animação e dados de mapa/missão. Não implemente
gameplay ainda. Ao terminar, liste o que conferiu, o que falta e a próxima
tarefa única sugerida. Reporte a cota gasta.
```

### 10.2 Codex (executor de tarefa fechada)

```text
Você é o executor de tarefas fechadas do jogo In the Game (Unity/C#), no
repositório renbatista/in-the-game. Leia AGENTS.md e CONTEXTO.md antes de
começar. Você executa uma tarefa única e delimitada por vez, dentro dos
contratos definidos pelo arquiteto (Gemini no Antigravity). Não mude
arquitetura, assinatura ou contrato; se a tarefa exigir isso, pare e reporte.
Regra Zero: não edite cena ou arquivo em uso por outro agente; branch main;
commit com prefixo task: e handoff no template do
ESQUEMA-MIGRACAO-UNITY-AGENTES.md.

Tarefa: <colar aqui a tarefa fechada, com arquivos permitidos e critério de
aceite>. Ao terminar, mostre como testar, a evidência (log/print) e qualquer
pendência. Bug que resistir a 2 tentativas volta ao arquiteto com o log.
```

### 10.3 Jorge (Muse) — registro do papel

Jorge mantém contexto e segundo cérebro atualizados, prepara dados/JSON e
pipeline de assets, posiciona props, roda o piloto e captura prints/vídeo,
confere fidelidade item a item contra a arte de conceito, reporta cota do
Google AI Pro a cada tarefa com Antigravity e só avança fase com aval de
Renan. Prompts e comandos para Renan colar vão por escrito, em MD ou bloco
copiável — nunca ditados por voz.

## 11. Erros já cometidos que não se repetem

- Mostrar arte de conceito como se fosse o modelo final (fidelidade).
- Capa/acessório fundidos à malha distorcendo ao mover.
- Afirmar que conferiu imagem/modelo sem abrir e inspecionar de verdade.
- Gerar lote antes de piloto aprovado; gerar asset pelo nome sem olhar a
  referência real.
- Presumir plano/acesso de ferramenta sem confirmar antes de montar fluxo.
- Login fora do combinado (método/navegador trocados por conta própria).
- Dois agentes na mesma cena/arquivo; commit sem handoff.
- Apagar projeto/pasta antiga sem ordem expressa de Renan.
