# AR Combat Engine

Jogo mobile de combate em realidade aumentada: câmera traseira ao vivo, arma virtual em primeira pessoa, inimigos virtuais, mira, disparo e progressão por ondas.

## Estado atual

**REV 0.3 — núcleo de combate local implementado; validação Unity/Android pendente**

- [x] Base Unity 6 + AR Foundation + ARCore.
- [x] Câmera AR, arma virtual procedural, retículo e botão de disparo.
- [x] Raycast de combate, dano e eliminação de alvos.
- [x] Sistema de carregador, munição reserva e recarga manual/automática ao esvaziar.
- [x] Ondas progressivas de inimigos virtuais com movimento lateral.
- [x] Pontuação, eliminações, contador de onda e HUD de munição.
- [x] Solicitação de environment depth e bloqueio de acerto por superfície real mais próxima, quando suportado.
- [ ] Executar o gerador no Unity Editor e compilar APK Android.
- [ ] Testar câmera, mira, disparo, recarga, ondas e oclusão no Poco M3 Pro 5G.

## Stack

- Unity 6 (6000.0 ou superior)
- AR Foundation 6.3
- ARCore XR Plugin 6.3 (Android)
- C# / Unity Physics / UGUI / Input System

## Estrutura

- `Assets/Scripts/AR`: sessão AR e validação de profundidade.
- `Assets/Scripts/Combat`: arma, munição, alvos, ondas, movimento e HUD.
- `Assets/Editor`: gerador da cena de combate.
- `docs/architecture`: decisões e histórico de revisões.
- `Packages/manifest.json`: dependências Unity fixadas.

## Gerar a cena jogável

1. Abrir a raiz do repositório no Unity Hub com Unity 6 e Android Build Support.
2. Aguardar resolução dos pacotes e compilação dos scripts.
3. Em Project Settings > Player > Active Input Handling, selecionar **Input System Package (New)**.
4. Executar **AR Combat > Build REV 0.3 Playable Combat Scene**.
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

Esta revisão é um protótipo de combate local. Ainda não inclui multiplayer, rede, contas, matchmaking, animação avançada de arma, áudio final, modelos profissionais de personagens, detecção de jogadores reais ou persistência de partidas.

## Serviços

GitHub mantém o código e revisões. Supabase e Render serão integrados quando identidade, partidas online, estatísticas persistentes ou matchmaking entrarem no escopo; não são necessários para o loop local de combate.

## Validação

Os arquivos REV 0.3 foram publicados na branch `rev/rev-0.3-combat-playable`. A compilação Unity, geração da cena, APK e teste físico ainda precisam ser executados no Unity Editor e no aparelho Android. Não considerar a revisão validada até esses testes serem concluídos.
