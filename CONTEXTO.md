# CONTEXTO.md — In the Game (Unity)

Estado atual do projeto para alinhamento rápido entre Renan, Gemini (Antigravity), Codex e Jorge (Muse).

**Última atualização:** 2026-12-27

## 0. Protótipo jogável completo (26/12/2026)

> **Separação Web × Unity (27/12/2026):** o protótipo web/mobile (antiga pasta `docs/`) e seus 4 modelos `.glb` foram movidos para um projeto e repositório independente em `E:\InTheGameWeb` (`renbatista/in-the-game-web`). Este repositório (`E:\InTheGame`) permanece **100% focado no projeto Unity (PC)**.

Construído e testado em Play Mode seguindo o roteiro aprovado pelo Renan:

- **Ordem das cenas em `EditorBuildSettings`:**
  1. `Assets/Cenas/Fase0_Quarto.unity` — Introdução POV no quarto (caneca de café → PC → biblioteca com saldo R$ 20,00 e anúncio oculto *In The Game* → compra/instalação/JOGAR → efeito de sucção para tela → seleção de classe com status reais Nv 1).
  2. `Assets/Cenas/Fase1_Vila.unity` — Vila cercada (hub) com `Mestre da Vila` (3 missões encadeadas: 3 Slimes → 2 Goblins + 2 Demônios → Troll), `Mercadora` (Loja: Poção Vida/Mana 15g), `Estalajadeiro` (Pousada 20g), 3 aldeões com falas genéricas, barreira seletiva no portão (`MonsterBlocker`: Player passa, inimigos ficam bloqueados) e portal para o Vale.
  3. `Assets/Cenas/Fase2_ValeDoCorrego.unity` — Área de farm fora da vila com 4 Slimes, 3 Goblins, 3 Demônios Voadores (escalam a cada 3 níveis do jogador: faixas `1–3`, `4–6`, `7–9`, `10`), ponte, moinho, boca da caverna (`05-caverna-portal`) e portais de volta/chefe.
  4. `Assets/Cenas/Fase3_CovilDoTroll.unity` — Arena fechada (`10-arena-runa`) com o chefe **Troll** fixo no nível 10 (`520 HP`, sem respawn) e portal de retorno.
  5. `Assets/Scenes/SampleScene.unity` — preservada.
- **Sistemas em `Assets/Scripts/RPG/` e `Assets/Scripts/Intro/`:** `GameSession.cs`, `PlayerStats.cs`, `PlayerCombat.cs`, `EnemyController.cs`, `NpcInteractable.cs`, `PrototypeHUD.cs`, `BedroomIntroController.cs` e `Assets/Scripts/World/MonsterBlocker.cs`.
- **Inimigos CC0 (`Ultimate Monsters` / Quaternius):** 4 prefabs em `Assets/Prefabs/Inimigos/` (`PF_Inimigo_Slime`, `PF_Inimigo_Goblin`, `PF_Inimigo_DemonioVoador`, `PF_Chefe_Troll`) com `M_MonstersAtlas.mat`, `AnimatorController`s mapeados aos clipes reais e `License.txt` (CC0). Os `.fbx` brutos ficam locais/Drive e ignorados em `.gitignore`.
- **Protagonista reutilizável:** `Assets/Prefabs/Player_Prototipo.prefab` (base `Player_InTheGame` + 3 kits skinned via `ClassKitsSetup` + `PlayerStats`, `PlayerCombat`, `PrototypeHUD`).
- **Builders:** `Assets/Scripts/Editor/Inimigos/EnemyPrefabsSetup.cs`, `Assets/Scripts/Editor/Prototipo/PrototypeWorldBuilder.cs`, `Assets/Scripts/Editor/Prototipo/BedroomIntroBuilder.cs`.
- **Remoções pedidas:** removidos `Fase1_PracaDaPadaria.unity`, `Fase1PracaBuilder.cs` e `Fase1_PracaTerrainData.asset` (reaproveitando os assets em `Assets/Prefabs/Vila/`, `Assets/Kits/`, `Assets/Personagem/`).
- **Provas visuais em `Capturas/`:** `inimigos-escala.png`, `fase0-quarto-pc.png`, `fase1-vila.png`, `fase2-vale-farm.png`, `fase3-covil-troll.png`.
- **Pacotes da Asset Store integrados (26/12/2026 — pastas de terceiros ficam locais via `.gitignore`):**
  - **Human Melee Animations FREE** (`Kevin Iglesias`): `HumanM@Attack1H01_R` (`AttackMelee`, 1,10s) e `HumanM@Attack2H01` (`AttackSpecial`, 1,60s) ligados em `AC_BaseCharacter.controller` e disparados por `PlayerCombat.cs`.
  - **ShoreLine: Stylized Water for URP** (`Water_Toon.mat`): aplicado na fonte da Vila (`Agua_Fonte`) e no córrego sob a ponte do Vale (`Corrego_ShoreLine`).
  - **ToonTastic - Modular Potion Pack**: 6 frascos na bancada da Loja na Vila usando materiais URP glossy (`Mat_Potion_Red_URP` / `Mat_Potion_Blue_URP`).
  - **Wind Grass - Interaction**: `Grass_Patch.prefab` espalhado na Vila (`28`) e Vale (`40`) com `GrassInteractor.cs` enviando `_GlobalPlayerPos` para o shader (`Mat_WindGrass_URP.mat`). *(Nota: tom ainda pálido/azulado sob a iluminação atual; *Looksmith Lite* de 226 MB ficou para depois.)*
- **Novas provas visuais em `Capturas/`:** `fase1-vila-assets.png`, `fase1-loja-pocoes.png`, `fase2-vale-assets.png`.

---

## 1. Resumo executivo

- Por decisão do Renan na noite de 23/12/2026, o **In the Game** migrou definitivamente para a **Unity** (motivo: nível da engine e mercado de trabalho em C#/Unity para a carreira em ADS).
- A pasta antiga foi apagada por ordem do Renan, mantendo apenas os assets gerados no Colab em 23/12/2026 (fora do repo por enquanto), exceto o personagem principal, que será refeito.
- O histórico do Git foi reiniciado limpo na branch única `main`, contendo apenas o projeto Unity 6.7 LTS diretamente na raiz `E:\InTheGame` (commit base: `21b5c9b`).
- Repositório remoto: `renbatista/in-the-game` (GitHub, branch `main`).

## 2. Inventário técnico confirmado

| Item | Estado / Versão |
| --- | --- |
| **Unity Editor** | `6000.7.1f1` (Unity 6.7 LTS), aberto em `E:\InTheGame` |
| **Render Pipeline** | URP (`com.unity.render-pipelines.universal` `17.7.0`) |
| **Input System** | `com.unity.inputsystem` `6.7.0` |
| **Pipeline / MCP** | `com.unity.pipeline` `1.2.0` + MCP oficial `unity` ativo no Antigravity e Codex |
| **Cloth** | `com.unity.modules.cloth` `1.0.0` (disponível para capa separada) |
| **Version Control** | `Visible Meta Files` (`ProjectSettings/VersionControlSettings.asset`) |
| **Asset Serialization** | `Force Text` / `m_SerializationMode: 2` (`ProjectSettings/EditorSettings.asset`) |
| **Gitignore** | `.gitignore` padrão Unity na raiz |
| **Cena inicial** | `Assets/Scenes/SampleScene.unity` (aberta, ativa, limpa, 3 objetos raiz) |
| **Pendentes (não instalados ainda)** | `Cinemachine`, `glTFast` (ou conversão GLB → FBX no Blender) e avaliação de **Git LFS** antes de assets pesados |

> **Nota:** `Cinemachine` e `glTFast` não foram instalados nesta etapa. Nenhuma instalação ocorre sem aval do Renan.

## 3. Escopo e estilo vigentes

- **Jogo:** RPG de ação em terceira pessoa com 3 classes (Guerreiro academia, Arqueiro entregador, Mago programador), mesmo protagonista negro (cabelo liso preto com degradê nas laterais e topete solto — sem coque, trança ou cabelo enrolado; óculos; barba curta; item muda atributo, não roupa).
- **Introdução:** apenas cena POV no quarto (teto, sentar na cama, suspiro, diálogos/expressões) até ser sugado pela tela do PC. Sem point-and-click, visual novel ou rotina/relógio/energia.
- **Primeira área:** Vila do Forno Alto e missão "A cesta do Capitão" (inimigo comum: Entregador Apressado; chefe: Capitão da Quadra).
- **Estilo visual (em aberto):** **sem handpainted**. Candidatos: **toon/cel shading**, **low poly facetado** ou **híbrido**. Decisão final apenas após o piloto jogável mínimo.
- **Assets:** capa separada com `Cloth` (nunca fundida); grimório e poções rígidos no cinto; licença comercial obrigatória; piloto antes de lote.

## 4. Decisões e pendências abertas (aguardando Renan)

1. **Veredito do modelo da Supavoxel (prioridade):** decidir se serve como personagem hoje, serve com ajustes ou não serve. Não gerar personagem novo antes desse veredito.
2. **Estilo final:** escolher entre toon/cel shading, low poly facetado ou híbrido vendo o piloto rodando.
3. **Infraestrutura da Fase 1/2:** aval para instalar `Cinemachine` e `glTFast` (se não optar por conversão FBX via Blender por asset) e decidir sobre ativar **Git LFS** antes de subir modelos/texturas grandes.

## 5. Status das fases da migração

### Fase 0 — Portões antes de começar
- [x] Aval do Renan e instalação do Unity Hub / Unity 6.7 LTS (`6000.7.1f1`).
- [x] Projeto URP criado na raiz `E:\InTheGame`, com `com.unity.pipeline` e MCP `unity` ativos, commitado na `main`.
- [x] `AGENTS.md` e `CONTEXTO.md` criados na raiz, fiéis aos documentos de migração.
- [ ] Veredito do modelo da Supavoxel (prioridade atual).

### Fase 1 — Fundação
- [x] `Visible Meta Files`, `Force Text` e `.gitignore` Unity confirmados.
- [ ] Confirmar instalação/estratégia de `Cinemachine`, `glTFast` e Git LFS.
- [ ] Definir estrutura de pastas de código/assets e escrever contratos C# (controle do jogador, câmera orbital com zoom no scroll, animação, interação, dados de mapa/missão) — sem gameplay ainda.

### Fase 2 — Piloto jogável mínimo (prova antes do lote)
- [ ] Rua curta com 2–3 casas existentes importadas, chão e colisão.
- [ ] Protagonista andando/correndo + câmera orbital com zoom no scroll (ref.: padrão 8,5 m, limites 3–16 m, suavizado).
- [ ] Capa separada com `Cloth` e grimório/poções rígidos no cinto.
- [ ] Shader toon e/ou facetado para decisão de estilo do Renan.
- [ ] Aceite com vídeo do piloto + captura lado a lado com a arte de conceito.

### Fase 3 — Vila e missão
- [ ] Reconstruir Vila do Forno Alto (desenho JSON reaproveitado; construtor em C#) e missão "A cesta do Capitão".

### Fase 4 — Lote de assets
- [ ] Somente após piloto aprovado e veredito Supavoxel, com referências aprovadas e licenças comerciais registradas.

## 6. O que atravessa vs. o que é refeito

- **Atravessa:** conceito/escopo/design, artes de referência, modelos 3D existentes (casas TRELLIS.2, personagens, props), desenho da vila em JSON, repositório e método de trabalho.
- **É refeito:** cenas/prefabs/iluminação/materiais URP, scripts em C#, Animator e retarget Humanoid, shader URP, capa com `Cloth`, `AGENTS.md` e contratos.

## 7. Mapa de documentos na raiz

- [`AGENTS.md`](AGENTS.md) — regras, papéis, Regra Zero, padrões C#, pipeline e template de handoff.
- [`CONTEXTO.md`](CONTEXTO.md) — estado atual, inventário técnico, decisões pendentes e fases.
- [`ESQUEMA-MIGRACAO-UNITY-AGENTES.md`](ESQUEMA-MIGRACAO-UNITY-AGENTES.md) — documento-base de migração e prompts de entrada.
- [`MIGRACAO-UNITY.md`](MIGRACAO-UNITY.md) — resumo executivo da decisão de migração para Unity.
