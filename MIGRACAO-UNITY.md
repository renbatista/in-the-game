# In the Game — migração para Unity

Decisão de Renan na noite de 23/12/2026: migrar os esforços do In the Game
para a Unity e esquecer o Godot neste projeto. Projetos Godot existentes
são excluídos por ordem dele, mantendo só os assets do Colab de
23/12/2026, exceto o personagem principal.

## O que atravessa a migração

- Conceito, escopo e design: RPG de ação em terceira pessoa, Vila do Forno
  Alto, missão "A cesta do Capitão", classes e identidade do protagonista.
- Artes de referência e direção de estilo (sem handpainted; toon e low poly
  facetado são as opções que ele achou boas — decisão final pendente).
- Modelos 3D existentes (casas TRELLIS.2, personagens, props): GLB entra na
  Unity via pacote glTFast ou conversão para FBX no Blender, caso a caso.
- Mapas descritos em JSON: o desenho da vila se reaproveita; o construtor de
  mapa é reescrito em C#.
- Repositório renbatista/in-the-game e método de trabalho (CONTEXTO.md,
  segundo cérebro, piloto antes do lote, um passo de cada vez com aval).

## O que é refeito

- Cenas, prefabs, iluminação e materiais (URP).
- Scripts de gameplay em C# (controle em terceira pessoa, câmera com zoom no
  scroll, combate, missão, interface).
- Máquina de animação (Animator) e retarget Humanoid.
- Shader toon/facetado no URP.
- Capa como peça separada com Cloth da Unity sobre malha com skin;
  grimório e poções como peças rígidas presas ao osso do cinto.
- AGENTS.md e contratos dos agentes adaptados à Unity (cenas em Force Text,
  cuidado com arquivos .meta, nunca dois agentes na mesma cena).

## Rota proposta

1. **Ambiente:** Unity Hub + Unity 6.7 LTS (suporte longo) no PC de Renan,
   conta Unity Personal gratuita (grátis até US$ 200 mil de receita e
   financiamento; taxa por instalação cancelada). Instalação e login só com
   aval dele, pelo navegador/PC dele.
2. **Piloto jogável mínimo (antes de migrar o resto):** rua curta com 2–3
   casas existentes, protagonista andando/correr com câmera orbital e zoom
   no scroll, capa separada com Cloth, grimório e poções no cinto.
   Critério de aceite: vídeo do piloto + captura no mesmo ângulo da arte de
   conceito, para ele julgar fidelidade e capa com os olhos.
3. **Estilo fechado no piloto:** toon, low poly facetado ou híbrido, decidido
   por ele vendo o piloto rodando, não por descrição.
4. **Vila e missão:** reconstruir a Vila do Forno Alto e "A cesta do
   Capitão" sobre o piloto aprovado.
5. **Lote de assets:** só depois do piloto e do veredito do modelo da
   Supavoxel (prioridade atual), com referências aprovadas antes.

## Estrutura no repositório

- Projeto Unity em pasta própria dentro do repositório (ex.: `unity/`),
  sem apagar o histórico Godot.
- `.gitignore` padrão Unity; avaliar Git LFS para modelos e texturas grandes.
- Branch única `main`, Regra Zero mantida: nunca dois agentes na mesma cena.

## Pendências de decisão dele

- Autorizar instalação do Unity Hub/Editor e criação/login da conta Unity.
- Estilo final entre toon, low poly facetado ou híbrido, após o piloto.
