# AGENTS.md — In the Game (Unity)

Guia operacional obrigatório para qualquer agente (Gemini/Antigravity, Codex, Jorge/Muse) que atuar no repositório `renbatista/in-the-game` (`E:\InTheGame`).

## 1. Leitura obrigatória antes de qualquer ação

Abra `E:\InTheGame` como workspace (nunca atue em conversa avulsa) e leia na íntegra:
1. `AGENTS.md` (este arquivo)
2. `CONTEXTO.md`
3. `ESQUEMA-MIGRACAO-UNITY-AGENTES.md`
4. `MIGRACAO-UNITY.md`

Não implemente gameplay, não instale pacotes e não mude escopo, estilo ou arquitetura sem aval explícito do Renan.

## 2. Escopo vigente (congelado sem aval do Renan)

- **Gênero:** RPG de ação em **terceira pessoa**, combate determinado pela classe.
- **Classes:** Guerreiro (academia), Arqueiro (entregador) e Mago (programador). Mesmo protagonista negro nas três — muda apenas roupa e atributos. Item muda atributo, não a roupa.
- **Identidade do protagonista:** cabelo liso preto com degradê nas laterais e topete solto (**sem** coque, **sem** trança, **sem** cabelo enrolado), óculos e barba curta.
- **Introdução no mundo real:** somente a cena POV (abre os olhos olhando o teto, senta na cama, suspira, diálogos/expressões) até ser sugado pela tela do PC. Sem point-and-click, sem visual novel e sem loop de rotina/relógio/energia.
- **Primeira área jogável de referência:** Vila do Forno Alto e missão **"A cesta do Capitão"**. Inimigo comum: Entregador Apressado. Chefe: Capitão da Quadra.
- **Direção de estilo (em aberto):** **sem handpainted**. Opções aprovadas como candidatas nas artes de 23/12/2026: **toon/cel shading**, **low poly facetado** ou **híbrido** (facetado leve + sombreamento toon). Decisão final somente vendo o piloto rodando. Nada quadrado, nada massinha, nada chibi.
- **Uso comercial:** o jogo visa comercialização futura. Licença comercial de todo asset e ferramenta importa desde já. Nada de gastar crédito, assinar ou comprar asset sem aval do Renan. Limite gratuito nunca se contorna com outro e-mail/IP.
- **Escopo limpo:** projetos separados não são mencionados nem misturados a este. A pasta antiga de engine anterior foi apagada por ordem do Renan, preservando apenas os assets gerados no Colab em 23/12/2026 (exceto o personagem principal, que será refeito de outra forma).

## 3. Divisão de papéis

| Quem | Papel | Faz | Não faz |
| --- | --- | --- | --- |
| **Renan** | Dono do projeto | Aprova escopo, esboço, estilo e gasto; testa no Windows; cola prompts; palavra final | — |
| **Gemini (Antigravity)** | Arquiteto principal | Arquitetura Unity/C#, contratos entre sistemas, base do projeto URP, física/câmera/shader, corrige bug que resistiu a 2 tentativas | Conteúdo em volume; mudar escopo/estilo sem aval |
| **Codex (gratuito)** | Executor de tarefa fechada | Tarefa única e bem delimitada dentro dos contratos: script isolado, conversão, teste, correção pontual | Arquitetura; mudar assinatura/contrato; cena que outro agente está editando |
| **Jorge (Muse)** | Contexto, conteúdo e QA visual | `CONTEXTO.md`/segundo cérebro, dados/JSON, posicionamento de props, pipeline de assets (Blender/otimização), rodar e capturar prints/vídeo, conferir fidelidade item a item, reportar cota | Arquitetura sem combinar; afirmar que conferiu sem abrir/inspecionar |

- **Claude Code** segue fora até haver plano pago.

## 4. Regras operacionais

- **Regra Zero:** nunca dois agentes editando a mesma cena ou o mesmo arquivo ao mesmo tempo.
- **Branch única:** `main`. Código só no Git; Google Drive é acervo de mídia.
- **Ordem de bastão:** quem termina commita e dá push, Renan dá `git pull` na pasta dele, e só então o próximo agente começa. Todo fim de tarefa gera handoff no template da seção 7.
- **Regra de cota:** tarefas em lote em vez de pingado; modelo leve para tarefa mecânica, modelo forte para arquitetura. Jorge reporta quanto da cota do Google AI Pro foi gasto ao fim de cada tarefa com Antigravity.
- **Instalação e login:** somente com aval do Renan, no PC/navegador dele. Se cair em autenticação/código por e-mail, parar e avisar — nunca trocar de navegador nem de método por conta própria.
- **Prefixos de commit obrigatórios por papel:**
  - `arch:` — Gemini (Antigravity)
  - `task:` — Codex
  - `feat:` / `content:` — Jorge (Muse)
  - `pipeline:` — assets e dados

## 5. Ambiente e padrões Unity / C#

- **Engine:** Unity 6.7 LTS (`6000.7.1f1`) com **URP** (Universal Render Pipeline). Nada de HDRP por enquanto.
- **Raiz do projeto:** `E:\InTheGame` (histórico do Git reiniciado limpo na `main`).
- **Configurações obrigatórias:**
  - Version Control: **Visible Meta Files** (atenção sempre aos arquivos `.meta`).
  - Asset Serialization: **Force Text** (cenas e prefabs em texto comparável no Git).
  - `.gitignore` padrão Unity na raiz; avaliar **Git LFS** antes do primeiro commit pesado de modelos/texturas.
  - Input System novo (`com.unity.inputsystem`), `com.unity.pipeline` + MCP oficial `unity` ativos.
  - Previstos para a fundação/piloto (não instalar sem aval): **Cinemachine** (câmera em terceira pessoa) e **glTFast** (importar GLB) ou conversão GLB → FBX no Blender caso a caso (decidir por asset e registrar).
- **Padrões C#:**
  - Um script por responsabilidade.
  - Identificadores em inglês no código; comentários, documentação, explicações e mensagens de commit em português do Brasil (pt-BR).
  - Nada de `FindObjectOfType` / `GameObject.Find` em caminho quente; usar referências pelo Inspector ou injeção explícita conforme contrato do arquiteto.
  - Sem singleton novo sem aprovação do arquiteto. Contratos/eventos definidos antes da implementação.
  - Valores de gameplay em `ScriptableObject` ou JSON de dados (nunca espalhados/hardcoded).
  - Todo bug corrigido ganha teste de regressão (EditMode/PlayMode quando couber) e registro no segundo cérebro (`contexto/`): erro, causa e correção.
  - Bug que resistir a **2 tentativas** volta ao arquiteto com o log completo.

## 6. Pipeline de assets, capa separada e piloto antes do lote (regra dura)

A imagem gerada é **conceito**, não promessa de modelo. Fidelidade se constrói nesta ordem, um passo de cada vez mostrando ao Renan:

1. **Folha de referência aprovada** (frente, costas, perfil) no estilo escolhido, com identidade conferida item a item.
2. **Corpo limpo** sem capa e sem acessórios do cinto, proporção adulta, pose adequada para rig (braços afastados do tronco, dedos, pés retos).
3. **Rig** (Mixamo/Humanoid ou Blender) com pesos conferidos em idle, andar, correr e ataque antes de vestir qualquer peça.
4. **Capa separada**, modelada no Blender sobre o corpo já rigado, malha própria com skin e gola presa aos ombros. Na Unity, usar **Cloth** sobre a malha com restrições pintadas (gola fixa, liberdade crescente até a barra) e cápsulas de colisão no tronco/pernas. **Nunca** capa fundida ao corpo; **nunca** capa seguindo o braço.
5. **Grimório, poções, pergaminhos e chaves** como peças rígidas separadas, presas ao osso do quadril/cinto (poção pode ter balanço leve e limitado). Ao usar o grimório, troca a peça do cinto pela peça na mão.
6. **QA visual obrigatório:** captura no mesmo ângulo da arte de conceito, lado a lado, mais vídeo curto de idle/andar/correr/ataque. Jorge confere item a item (cabelo, óculos, barba, capa, cinto, mãos, pés) antes de afirmar que conferiu. Sem foto/modelo real conferido, não sai entrega.
7. **Licença comercial registrada** de cada asset/ferramenta antes de entrar no jogo (ex.: Tripo Free não é comercial; Hunyuan é restritivo; conferir Mixamo, AccuRIG, Supavoxel e cada modelo do Colab/TRELLIS.2).

**Piloto antes de lote:** é proibido reconstruir a vila inteira ou gerar lote de assets antes do piloto jogável mínimo (rua curta com 2–3 casas, protagonista andando/correndo, câmera orbital com zoom no scroll, capa com Cloth, acessórios no cinto, shader toon/facetado) ser aprovado pelo Renan por vídeo e captura lado a lado.

## 7. Template de handoff obrigatório

Toda passagem de bastão deve encerrar com este bloco:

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

## 8. Erros já cometidos que não se repetem

- Mostrar arte de conceito como se fosse o modelo final (fidelidade).
- Capa/acessório fundidos à malha distorcendo ao mover.
- Afirmar que conferiu imagem/modelo sem abrir e inspecionar de verdade.
- Gerar lote antes de piloto aprovado; gerar asset pelo nome sem olhar a referência real.
- Presumir plano/acesso de ferramenta sem confirmar antes de montar fluxo.
- Login fora do combinado (método/navegador trocados por conta própria).
- Dois agentes na mesma cena/arquivo; commit sem handoff.
- Apagar projeto/pasta antiga sem ordem expressa de Renan.
