# AR Combat Engine

Jogo mobile de combate em realidade aumentada: câmera traseira ao vivo, arma virtual em primeira pessoa, inimigos virtuais, mira, disparo e progressão por ondas.

## Estado atual

**REV 0.5 — geração automática da cena AR e pipeline remoto Android implementados; build depende dos secrets de licença Unity**

- [x] Base Unity 6 + AR Foundation + ARCore.
- [x] Câmera AR, arma virtual procedural, retículo e botão de disparo.
- [x] Raycast de combate, dano e eliminação de alvos.
- [x] Sistema de carregador, munição reserva e recarga manual/automática ao esvaziar.
- [x] Ondas progressivas de combatentes humanoides 3D procedurais com movimento lateral.
- [x] Animação de recuo da arma sincronizada ao disparo.
- [x] Pontuação, eliminações, contador de onda e HUD de munição.
- [x] Solicitação de environment depth e bloqueio de acerto por superfície real mais próxima, quando suportado.
- [x] Geração automática da cena no pipeline remoto de build.
- [x] Configuração automática do ARCore Loader e inicialização XR no startup.
- [x] Workflow GitHub Actions para APK Android ARM64/IL2CPP e artifact.
- [ ] Cadastrar secrets de licença Unity e executar build remoto com sucesso.
- [ ] Testar câmera, mira, disparo, recarga, ondas e oclusão no Poco M3 Pro 5G.

## Stack

- Unity 6 (6000.0 ou superior)
- AR Foundation 6.3
- ARCore XR Plugin 6.3 (Android)
- C# / Unity Physics / UGUI / Input System

## Estrutura

- `Assets/Scripts/AR`: sessão AR e validação de profundidade.
- `Assets/Scripts/Combat`: arma, apresentação/recuo, munição, combatentes, ondas, movimento e HUD.
- `Assets/Editor`: gerador da cena de combate.
- `docs/architecture`: decisões e histórico de revisões.
- `Packages/manifest.json`: dependências Unity fixadas.

## Gerar a cena jogável

1. Abrir a raiz do repositório no Unity Hub com Unity 6 e Android Build Support.
2. Aguardar resolução dos pacotes e compilação dos scripts.
3. Em Project Settings > Player > Active Input Handling, selecionar **Input System Package (New)**.
4. Executar **AR Combat > Build REV 0.4 AR FPS Combat Scene**.
5. Em Project Settings > XR Plug-in Management > Android, habilitar ARCore.
6. Selecionar Android como plataforma ativa e gerar o APK.
7. Instalar no dispositivo e testar o ciclo de combate.

## Loop de combate implementado

- O jogador mira pelo centro da tela e dispara por hitscan.
- Cada disparo consome uma munição; o carregador tem 12 tiros e reserva inicial de 72.
- O botão RECARREGAR inicia recarga temporizada.
- Inimigos aparecem em ondas, movem-se lateralmente e recebem dano.
- Cada eliminação concede 100 pontos. As ondas aumentam a quantidade e a vida dos inimigos.
- Se environment depth estiver disponível, uma superfície física mais próxima bloqueia o dano ao alvo virtual. Sem depth, o combate virtual continua, mas a oclusão física não é garantida.

## Escopo ainda não implementado

Esta revisão é um protótipo de combate local. O cenário é a imagem da câmera traseira; não há mapa ou arena artificial. A arma recebe recuo visual ao disparar e os inimigos são combatentes humanoides procedurais com colisores nos segmentos. Ainda não inclui multiplayer, rede, contas, matchmaking, áudio final, modelos profissionais de personagens, detecção de jogadores reais ou persistência de partidas.

## Serviços

GitHub mantém o código e revisões. Supabase e Render serão integrados quando identidade, partidas online, estatísticas persistentes ou matchmaking entrarem no escopo; não são necessários para o loop local de combate.

## Validação

Os arquivos REV 0.5 foram publicados na branch `rev/rev-0.5-auto-ar-android-build`, empilhada sobre a REV 0.4. A compilação Unity e o APK ainda dependem dos secrets de licença e de uma execução bem-sucedida do workflow. O teste físico no Poco M3 Pro 5G permanece pendente. Não considerar a revisão validada até instalar e testar o APK no aparelho.
