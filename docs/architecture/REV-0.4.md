# REV 0.4 — experiência FPS em realidade aumentada

## Objetivo
A câmera traseira captura continuamente o ambiente físico. A experiência de combate é sobreposta a essa imagem: arma virtual em primeira pessoa, retículo central, controles touch, inimigos 3D e feedback de combate. Não existe mapa, arena ou cenário artificial.

## Adicionado
- Apresentação da arma com animação de recuo e retorno sincronizada ao evento real de disparo.
- Combatentes humanoides 3D leves, montados proceduralmente com segmentos e colisores independentes; o dano em qualquer segmento é encaminhado ao componente de vida do combatente.
- Materiais compartilhados por onda para reduzir alocações e draw-call/material churn.
- Registro de arquitetura e limitações da revisão.

## Preservado
- Base Unity 6, AR Foundation 6.3 e ARCore.
- Câmera AR, validação de profundidade, hitscan, munição, recarga, pontuação e ondas da REV 0.3.
- REV 0.1–0.3 permanecem no histórico Git; esta revisão parte diretamente do commit da branch REV 0.3.

## Alterado
- O alvo de teste em cápsula foi substituído por um combatente humanoide procedural com colliders nos segmentos.
- A arma procedural existente recebeu animação de recuo; não foi substituída por asset externo.

## Não removido
Nenhum subsistema anterior foi removido.

## Validação
- Código e integração Unity: publicados nesta branch.
- Compilação Unity, geração da cena, APK Android e teste físico: pendentes. O gerador de cena continua sendo uma ferramenta de Editor; ele não representa um mapa do jogo.
- O ambiente real continua sendo o cenário. Inimigos são posicionados em coordenadas do mundo AR, à frente da câmera no início da onda, e permanecem no mundo enquanto o jogador move o aparelho.

## Limitações conhecidas
- Os combatentes são modelos geométricos procedurais de protótipo, não personagens artísticos/animados de produção.
- A profundidade física permanece condicionada ao suporte disponibilizado pelo ARCore no dispositivo.
- A experiência ainda depende de uma cena inicial Unity configurada com os objetos AR e HUD pelo builder existente. A compilação remota automatizada e o bootstrap de inicialização sem Editor ficam para a próxima integração.
