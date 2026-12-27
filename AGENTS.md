# AGENTS.md — In the Game (Unity)

RPG de ação em terceira pessoa, combate por classe (Guerreiro, Arqueiro, Mago — mesmo protagonista, muda roupa/atributos). Unity 6.7 LTS + URP em `E:\InTheGame`, repo `renbatista/in-the-game`, branch única `main`. Uso comercial futuro: licença de asset/ferramenta importa desde já.

> **Fronteira de projeto:** este repositório é **exclusivamente** o projeto Unity (PC). A versão web/mobile (`docs/` antigo) foi separada em projeto/repositório próprio (`E:\InTheGameWeb` / `renbatista/in-the-game-web`) e não deve voltar a ser misturada aqui.

## Pastas
- `Assets/` cenas, prefabs, scripts (um script por responsabilidade; identificadores em inglês, comentários/commits em pt-BR).
- `Assets/Personagem/` protagonista e peças de classe — asset aprovado não se sobrescreve.
- `Capturas/` screenshots e vídeos de prova.
- `CONTEXTO.md` estado e decisões; ler antes da tarefa, atualizar ao terminar. Detalhe mora lá e nas skills, não aqui.

## Papéis e roteamento de modelo
- Renan aprova escopo, estilo e gasto. Gemini/Antigravity = arquiteto (arquitetura, contratos, física/câmera/shader). Codex gratuito = executor de tarefa fechada. Jorge = contexto, conteúdo e QA visual.
- Esforço: modelo forte (high) só para planejar/arquitetura/problema travado; medium para executar; leve para ler, listar e editar texto. Tarefa "faça o que a spec diz" nunca é high (skill `antigravity-quota-guard`).
- Regra Zero: nunca dois agentes na mesma cena/arquivo. Quem termina commita e dá push; Renan dá `git pull`; só então o próximo começa. Prefixos: `arch:` Gemini, `task:` Codex, `feat:`/`content:` Jorge, `pipeline:` assets/dados.

## Como trabalhar
1. Escopo vago passa por `grill-me` e vira spec curta aprovada. Tarefa grande quebra em tickets numerados, um por vez, cada um com critério de aceite mensurável definido ANTES (número, screenshot, teste).
2. Piloto antes de lote: nada de gerar lote ou reconstruir mapa antes do piloto aprovado por print/vídeo.
3. Código mínimo (`ponytail`): reutilizar e recurso nativo antes de sistema novo; dependência/pacote novo só com aval.
4. Verificação (`verification-before-completion` + `unity-mcp`): rodar no Editor, screenshot na cena, ler erros do Console. "Pronto" só com evidência desta execução; dizer o que não foi verificado.
5. Bug: `systematic-debugging`; resistiu a 2 tentativas, volta ao arquiteto com log completo. Bug corrigido ganha teste de regressão quando couber.
6. Cota é dinheiro: lote em vez de pingado, aviso antes de tarefa grande, reportar gasto ao terminar. Limite gratuito nunca se contorna com outro e-mail/IP.

## Estilo e personagem (fechado em 24/12/2026)
- Toon com textura desenhada à mão (hand-painted, pincelada visível), magia misturada com tecnologia. Nada quadrado, nada massinha, nada chibi.
- Base é só o protagonista todo de preto, sem óculos, cabelo liso preto com degradê nas laterais e topete solto (sem coque/trança/enrolado). Mede 1,75–1,80 m.
- Adorno de classe é peça separada acoplada sobre o base, nunca embutida nem fundida à malha; capa com Cloth, gola fixa nos ombros.
- Chão orgânico contínuo, caminho curvo; casa habitável tem interior em cena separada. Mapas: Praça da Padaria (hub), Vale do Córrego (combate), Morro das Lajes (vertical/chefão).
- Asset só entra conferido contra a referência aprovada (`visual-asset-consistency-qa`): escala, cor, identidade item a item. Arquivo salvo não é asset conferido.

## Segurança (nunca quebrar)
- Não mudar escopo/estilo/arquitetura, não gastar crédito/cota grande, não assinar/comprar/instalar sem aval explícito do Renan para aquilo.
- Nunca apagar asset aprovado, projeto ou pasta sem ordem expressa. Backup antes de acabamento.
- Login só pelo método/combinado do Renan; caiu em código/autenticação, parar e avisar — nunca trocar de navegador/método por conta própria.
- Projetos separados não se mencionam nem se misturam a este.

## Skills (`.agents/skills/`)
`antigravity-quota-guard` cota/roteamento · `grill-me` escopo · `ponytail` código mínimo · `verification-before-completion` prova · `systematic-debugging` bug · `visual-asset-consistency-qa` asset · `unity-mcp` Editor/MCP · `game-feel` impacto · `level-design` fase · `memory-curator` contexto.

## Handoff (fim de toda tarefa)
```text
HANDOFF — de: <agente> para: <agente> · commit: <hash>
Feito: · Arquivos: · Como testar: · Evidência (print/vídeo/log):
Pendências/riscos: · Próxima tarefa (uma só): · Cota gasta (se Antigravity):
```
