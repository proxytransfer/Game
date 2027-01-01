# REV 0.3 — Playable Local Combat

## Objetivo

Transformar a cena de diagnóstico REV 0.2 em um loop local de combate reproduzível: inimigos virtuais em ondas, movimento, dano, eliminação, munição, recarga e HUD.

## Preservado

- Unity 6 + AR Foundation 6.3 + ARCore XR Plugin 6.3.
- AR Session, XR Origin, AR camera e solicitação de environment depth.
- Arma em primeira pessoa, mira central, botão de disparo e raycast.
- Contrato `IDamageable` e validação de superfície física da REV 0.2.
- Histórico e arquivos anteriores; nenhum módulo anterior foi removido.

## Adicionado

- `CombatTargetMotion`: deslocamento lateral de alvos no espaço virtual.
- `CombatWaveSpawner`: ondas progressivas de inimigos, vida escalonada, pontuação e contagem de eliminações.
- `CombatHUDController`: atualização de munição, pontos, onda, inimigos restantes e estado de recarga.
- `WeaponReloadButtonBinder`: ligação do botão de recarga.
- `WeaponFireController`: carregador de 12 tiros, reserva inicial de 72, consumo por disparo, recarga temporizada e recarga automática ao esvaziar.
- `DamageableTarget`: eventos de vida e eliminação, com configuração de vida por instância.
- Gerador de cena REV 0.3 com HUD e botões DISPARAR/RECARREGAR.

## Loop jogável

1. O gerador cria a câmera AR e a arma virtual.
2. O spawner cria a primeira onda à frente da câmera.
3. O jogador alinha a mira central e toca DISPARAR.
4. O hitscan detecta o collider virtual; o dano reduz a vida do alvo.
5. Ao zerar a vida, o alvo é removido, soma 100 pontos e atualiza o contador.
6. Ao eliminar todos os alvos, uma nova onda inicia após o intervalo configurado.
7. Cada onda adiciona um inimigo e aumenta a vida dos alvos.
8. RECARREGAR repõe o carregador usando a munição reserva.

## Configuração e geração

1. Abrir o projeto no Unity 6 (6000.0 ou superior).
2. Aguardar Package Manager e compilação C#.
3. Configurar Active Input Handling como **Input System Package (New)**.
4. Executar **AR Combat > Build REV 0.3 Playable Combat Scene**.
5. Habilitar ARCore em XR Plug-in Management para Android.
6. Selecionar Android e compilar o APK.

## Limitações conhecidas

- Os inimigos são cápsulas virtuais de teste, não personagens com rig/animações.
- Movimento é lateral e local; não há IA tática nem navegação pelo ambiente.
- O combate é hitscan, não projétil balístico.
- O bloqueio por ambiente real depende da disponibilidade e qualidade do environment depth. Sem depth, o loop virtual continua, mas não se deve afirmar que móveis e paredes bloqueiam tiros.
- Não há multiplayer, matchmaking, contas ou persistência de partidas.
- Efeitos sonoros, animações de recuo, muzzle flash e assets finais de arma/personagem ficam para incrementos posteriores.

## Preservação / alteração / remoção

- **Preservado:** REV 0.1 e REV 0.2, incluindo o caminho de validação de profundidade.
- **Adicionado:** sistemas de onda, movimento de alvos, munição, recarga, HUD e controle de recarga.
- **Alterado:** controlador de disparo e alvo para integrar munição e eventos de eliminação; gerador da cena atualizado para REV 0.3.
- **Removido:** nada.

## Estado de validação

- **Publicado:** código-fonte na branch `rev/rev-0.3-combat-playable`.
- **Compilação C#:** pendente de Unity Editor.
- **Cena Unity:** gerador publicado; ainda precisa ser executado no Editor.
- **APK Android:** não gerado nesta execução.
- **Teste no Poco M3 Pro 5G:** pendente.
- **Aceitação:** não marcar REV 0.3 como validada até compilar, instalar e verificar o loop completo no aparelho.
