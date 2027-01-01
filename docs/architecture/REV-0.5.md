# REV 0.5 — inicialização automática AR e build Android remoto

## Objetivo
Eliminar a configuração manual da cena Unity para cada build e criar um caminho reproduzível de APK Android via GitHub Actions. O ambiente físico capturado pela câmera continua sendo o cenário; nenhuma arena ou mapa é criado.

## Preservado
- REV 0.1–0.4 e os sistemas de câmera AR, arma, HUD, disparo, munição, dano, ondas e profundidade.
- Unity 6.0.64f1, AR Foundation 6.3.0, ARCore XR Plugin 6.3.0 e XR Management 4.5.0.

## Adicionado
- `ARCombatCIBuilder`: entry point de CI que gera a cena, configura ARCore no target Android, habilita inicialização XR no startup e compila APK ARM64/IL2CPP.
- Geração de cena sem diálogos de Editor, com validação explícita do salvamento.
- Workflow `.github/workflows/android-arcombat.yml` para build manual, push da branch REV 0.5 e pull request da revisão.
- Publicação do arquivo `ARCombat.apk` como artifact do GitHub Actions.
- Guia de ativação da licença e execução do pipeline em `docs/build/ANDROID_CI.md`.

## Fluxo automático
1. GitHub Actions prepara Unity 6000.0.64f1 com módulo Android.
2. O método `ARCombat.Editor.ARCombatCIBuilder.BuildAndroid` troca o target para Android.
3. O pipeline configura Player Settings (ARM64, IL2CPP e Input System).
4. Configura XR Plug-in Management com ARCore Loader e `InitManagerOnStart=true`.
5. Gera `Assets/Scenes/ARCombat.unity` a partir do builder existente e registra a cena em Build Settings.
6. Compila `build/Android/ARCombat.apk`.
7. Valida a existência e tamanho do APK e publica artifact.

## Limitações e dependência externa
- A licença Unity não pode ser criada nem armazenada pelo agente. Para executar o build, o repositório precisa ter o secret `UNITY_LICENSE` com o conteúdo de um arquivo .ulf válido. O guia explica como obter e cadastrar a licença.
- O build de APK é automatizado, mas ainda depende da configuração inicial da licença Unity. Sem o secret, o workflow termina com erro explícito antes de consumir tempo de build.
- A geração de cena e a compilação não foram executadas nesta sessão; não declarar APK pronto até uma execução bem-sucedida do workflow.
- O APK resultante é build de desenvolvimento/debug para instalação e teste. Assinatura de distribuição Play Store não faz parte desta revisão.
- Teste físico no Poco M3 Pro 5G continua pendente.

## Removido
Nada. O gerador manual de cena continua disponível para uso no Editor; o CI passa a executar o mesmo gerador sem interação.

## Critério de aceite
- Workflow passa com licença válida.
- Logs confirmam loader ARCore atribuído e inicialização XR automática habilitada.
- Artifact APK existe, não está vazio e pode ser baixado.
- No aparelho: câmera traseira AR inicia sem mapa; arma/HUD aparecem; disparo, recarga e ondas funcionam.
