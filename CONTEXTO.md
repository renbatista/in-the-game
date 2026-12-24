# CONTEXTO.md — In the Game (Unity)

Estado atual do projeto para alinhamento rápido entre Renan, Gemini (Antigravity), Codex e Jorge (Muse).

**Última atualização:** 2026-12-24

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
