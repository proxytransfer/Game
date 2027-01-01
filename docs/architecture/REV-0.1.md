# REV 0.1 — AR Combat Foundation

## Objetivo

Validar o loop local de câmera real + arma virtual + mira + disparo + registro de impacto em alvos virtuais, antes de adicionar rede, contas ou persistência.

## Decisão de tecnologia

- Unity 6 / editor baseline 6000.0
- AR Foundation 6.3.0
- ARCore XR Plugin 6.3.0
- Unity Physics para colisões entre objetos virtuais
- C# para o núcleo próprio de combate

O AR Foundation é a camada multiplataforma; o ARCore XR Plugin fornece o provider Android. As versões dos dois pacotes devem permanecer alinhadas.

## Componentes implementados no repositório

- `ARSessionDiagnostics`: observa estado de tracking da sessão.
- `WeaponFireController`: cadência, raycast central, tracer e evento de disparo.
- `IDamageable`: contrato desacoplado de dano.
- `DamageableTarget`: alvo local com pontos de vida.

## Configuração obrigatória no Editor Unity

1. Criar uma cena `Assets/Scenes/ARCombat.unity`.
2. Adicionar `ARSession`.
3. Adicionar `XR Origin (Mobile AR)` com `AR Camera Manager` e `AR Camera Background`.
4. Habilitar ARCore em Project Settings > XR Plug-in Management > Android.
5. Configurar câmera como AR Required para a primeira build de teste.
6. Adicionar um objeto-alvo com Collider e `DamageableTarget`.
7. Adicionar `WeaponFireController` e associar a câmera AR.
8. Criar botão de disparo na UI e conectar seu OnClick a `WeaponFireController.Fire()`.

## Limite importante do primeiro disparo

O raycast da Unity só testa colliders do mundo virtual. Ele ainda não prova que uma parede ou móvel físico bloqueia o tiro. Para isso, a próxima camada é a integração de profundidade/oclusão ARCore e uma política de validação do ponto de impacto no espaço real.

## Fora do escopo da REV 0.1

- Multiplayer e sincronização de partidas.
- Dano em jogadores reais.
- Matchmaking e ranking.
- Persistência de partidas.
- Detecção corporal/pose.
- Armas ou conteúdos finais de produção.

## Infraestrutura

Supabase e Render ficam reservados para serviços online. A primeira validação é local e não depende de chamadas de rede. O projeto Supabase associado foi localizado e está saudável, mas sem tabelas; nenhum schema foi criado nesta revisão. O workspace Render Game foi localizado e não possui serviços; nenhum serviço foi provisionado nesta revisão.

## Critérios de aceite

- Projeto abre sem erro de resolução de pacotes.
- Sessão AR alcança estado de tracking.
- Fundo da câmera é exibido.
- Arma acompanha a câmera sem jitter excessivo.
- Toque dispara respeitando cadência.
- Alvo virtual perde HP uma única vez por disparo válido.
- Tracer é exibido e desaparece.
- Build Android instala e executa em dispositivo ARCore compatível.

## Estado de validação

**Publicado no GitHub:** sim, código-fonte e documentação inicial.
**Compilado no Unity Editor:** ainda não.
**APK instalado em aparelho:** ainda não.
**Teste físico ARCore/Depth:** ainda não.

Não declarar a REV 0.1 concluída até executar os critérios de aceite em dispositivo.