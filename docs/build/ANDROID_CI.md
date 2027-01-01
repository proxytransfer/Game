# Build Android remoto — Unity Build Automation

## Estado
O projeto não usa GitHub Actions para compilar. O caminho de build é o **Unity Build Automation (UBA)**, serviço oficial de build na nuvem da Unity.

## Preparação já incluída no repositório
- **Assets/Editor/ARCombatCIBuilder.cs** mantém o método de build manual e expõe **PrepareForUnityBuildAutomation()**.
- **Assets/Editor/ARCombatUBAHooks.cs** fornece o método de pre-export executado pelo UBA.
- O pre-export configura Android ARM64, IL2CPP, Input System, atribui o ARCore Loader, habilita inicialização XR automática, gera a cena AR e a registra em Build Settings.
- A cena usa a câmera traseira como mundo real. Não cria mapa ou arena artificial.
- Nenhuma licença, senha, serial ou keystore é armazenada no Git.

## Configuração inicial no Unity Dashboard
Esta etapa exige autenticação na conta Unity do proprietário do projeto; não pode ser concluída pelo acesso ao GitHub.

1. Abra [Unity Dashboard](https://dashboard.unity.com/) e entre na conta Unity.
2. Crie ou selecione um Unity Cloud Project para AR Combat.
3. Abra **DevOps → Build Automation** e conecte o repositório GitHub **proxytransfer/Game**.
4. Crie uma configuração de build apontando para a branch **rev/rev-0.5-test-ready**.
5. Configure o Editor Version como **6000.0.64f1** e a plataforma como **Android**.
6. Em **Advanced Settings → Pre-export Method**, informe exatamente:
   **ARCombat.Editor.ARCombatUBAHooks.PreExport**
7. Em **Scenes**, inclua **Assets/Scenes/ARCombat.unity**. O pre-export gera esse arquivo antes do build.
8. Salve a configuração e inicie **Build** no Dashboard.

## Artefato
- Plataforma: Android.
- Arquitetura: ARM64.
- Backend: IL2CPP.
- Formato: APK (desative Android App Bundle/AAB se a opção estiver disponível na configuração).
- Nome de produto: AR Combat.
- Identificador: **com.proxytransfer.arcombat**.

Após uma execução concluída com sucesso, abra os resultados do build no Unity Dashboard e baixe o APK. O link de instalação só será divulgado depois que o artefato existir e for verificado.

## Diagnóstico
- Se **ARCombat.Editor.ARCombatUBAHooks.PreExport** não for encontrado, confirme o nome completo e a branch conectada.
- Se a cena não for incluída, confira a lista **Scenes** da configuração UBA e o log do pre-export.
- Se o ARCore Loader não for atribuído, o pre-export falha explicitamente e o log registra a exceção.
- Se a build falhar após o pre-export, consultar o log UBA para identificar erro de pacote, módulo Android, compilação C# ou configuração de plataforma.

## Limites atuais
- A conexão da conta Unity e a criação da configuração UBA exigem acesso ao Unity Dashboard do proprietário.
- Nenhum APK foi compilado nesta revisão ainda.
- A instalação e o teste físico no Poco M3 Pro 5G permanecem pendentes.
- Não usar GitHub Actions como alternativa para este projeto.

## Segurança
Não versionar arquivos .ulf, senhas, tokens, serial Unity ou keystores.
