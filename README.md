# AR Combat Engine

Motor mobile de combate em realidade aumentada: câmera traseira ao vivo, arma virtual em primeira pessoa, mira, disparo e interação com o ambiente físico.

## Estado atual

**REV 0.1 — fundação do protótipo Android**

- [x] Repositório e arquitetura inicial definidos.
- [x] Unity 6 + AR Foundation 6.3 + ARCore XR Plugin selecionados.
- [x] Núcleo inicial de disparo por raycast e interface de dano.
- [ ] Cena Unity configurada com AR Session e XR Origin.
- [ ] Modelo 3D de arma e HUD conectados.
- [ ] Teste em dispositivo Android compatível com ARCore.
- [ ] Profundidade/oclusão real habilitada e medida.

## Stack

- Unity 6 (6000.0 ou superior)
- AR Foundation 6.3
- ARCore XR Plugin 6.3 (Android)
- C# / Unity Physics

## Estrutura

- `Assets/Scripts/AR`: estado e diagnóstico da sessão AR.
- `Assets/Scripts/Combat`: disparo, alvos e dano.
- `docs/architecture`: decisões e desenho técnico.
- `Packages/manifest.json`: dependências Unity fixadas.

## Primeiro fluxo jogável

1. Abrir a cena com AR Session + XR Origin e câmera AR.
2. Exibir a imagem da câmera traseira como fundo.
3. Renderizar a arma virtual em primeira pessoa.
4. Tocar no botão de disparo para lançar um raycast a partir do centro da mira.
5. Registrar impacto apenas em alvos com componente `DamageableTarget`.
6. Integrar Depth API/oclusão em etapa própria; raycast de física sozinho não detecta móveis reais.

## Infraestrutura de serviços

- **GitHub:** código-fonte e histórico de revisões.
- **Supabase:** identidade, perfis, estatísticas e persistência multiplayer quando esses módulos entrarem no escopo.
- **Render:** serviços de backend em tempo real/matchmaking quando houver necessidade de servidor. Não é dependência do protótipo AR local.

## Build

Abrir a raiz do repositório no Unity Hub com Unity 6 e Android Build Support, instalar as dependências do Package Manager e configurar a cena inicial conforme `docs/architecture/REV-0.1.md`.

> Estado de validação: o código-fonte inicial foi publicado; ainda não há build Android nem teste físico declarado.