# REV 0.5 — preparação AR automática e build Android remoto

## Objetivo
Preparar o projeto para gerar um APK Android pelo Unity Build Automation (UBA), sem depender do GitHub Actions. O ambiente físico capturado pela câmera continua sendo o cenário; nenhuma arena ou mapa artificial é criado.

## Preservado
- REV 0.1–0.4 e os sistemas de câmera AR, arma, HUD, disparo, munição, dano, ondas e profundidade.
- Unity 6.0.64f1, AR Foundation 6.3.0, ARCore XR Plugin 6.3.0 e XR Management 4.5.0.
- ARCombatCIBuilder.BuildAndroid() como entry point de build manual para ambientes Unity Editor compatíveis.

## Adicionado
- ARCombatCIBuilder.PrepareForUnityBuildAutomation(): preparação sem iniciar um build aninhado.
- ARCombatUBAHooks.PreExport(): hook compatível com o mecanismo de pre-export do Unity Build Automation.
- Guia docs/build/ANDROID_CI.md atualizado para a configuração UBA.

## Fluxo UBA
1. UBA obtém a branch rev/rev-0.5-test-ready do GitHub.
2. Unity 6000.0.64f1 importa e compila os scripts do projeto.
3. UBA executa ARCombat.Editor.ARCombatUBAHooks.PreExport.
4. O hook configura Android ARM64/IL2CPP/Input System, ARCore Loader e inicialização XR automática.
5. O hook gera Assets/Scenes/ARCombat.unity e registra a cena em Build Settings.
6. UBA compila o Player Android e publica o artefato no Dashboard.

## Removido
- Workflow .github/workflows/android-arcombat.yml e dependência de secrets/licenciamento do GitHub Actions.
- Instruções de ativação e execução pelo GitHub Actions.

## Limitações e dependências
- A conexão inicial da conta Unity, do repositório e da configuração de build precisa ser feita no Unity Dashboard autenticado pelo proprietário.
- A geração da cena e a compilação ainda não foram executadas nesta sessão.
- Não declarar APK pronto até existir uma build UBA bem-sucedida e um artefato APK verificável.
- O teste físico no Poco M3 Pro 5G continua pendente.

## Critério de aceite
- UBA executa o pre-export sem erro.
- Logs confirmam ARCore Loader e inicialização XR automática.
- A cena ARCombat é incluída no Player.
- O artefato APK existe, não está vazio e pode ser baixado.
- No aparelho: câmera traseira inicia sem mapa; arma/HUD aparecem; disparo, recarga e ondas funcionam.
