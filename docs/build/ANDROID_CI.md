# Build Android remoto — AR Combat

## O que já está automatizado
O workflow `.github/workflows/android-arcombat.yml` executa a geração da cena, a configuração do ARCore para inicialização automática e o build Android ARM64/IL2CPP. O resultado esperado é publicado como artifact `ARCombat-Android-REV-0.5`.

## Pré-requisito único: licença Unity
A Unity exige uma licença válida para executar o Editor no runner remoto. O projeto não contém nem deve versionar o arquivo de licença.

Para Unity Personal:
1. Em um computador que possa executar Unity Hub, entre com a conta Unity que será usada no build.
2. No Unity Hub, abra Preferences/Settings → Licenses → Add → Get a free personal license. Conclua a ativação para gerar o arquivo `.ulf`.
3. Localize o arquivo:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
4. Abra o repositório no GitHub → Settings → Secrets and variables → Actions → New repository secret.
5. Nome: `UNITY_LICENSE`. Valor: conteúdo integral do arquivo `.ulf`. Salve como secret, nunca como arquivo no repositório.
6. Crie também os secrets `UNITY_EMAIL` (e-mail da conta Unity) e `UNITY_PASSWORD` (senha da conta Unity), necessários pelo fluxo de ativação GameCI.
7. Para licença Personal, encerre a sessão do Unity Hub no computador usado para ativar, conforme o procedimento GameCI, para liberar a ativação local.

O arquivo .ulf pode ser criado em qualquer computador emprestado; não é necessário instalar o projeto Game nesse computador. Depois de cadastrar os três secrets, todo o processo de compilação ocorre no GitHub Actions.

Para licença Unity Pro/Plus, não use o procedimento Personal: configure os secrets `UNITY_SERIAL`, `UNITY_EMAIL` e `UNITY_PASSWORD` conforme a documentação GameCI.

## Executar o build
1. Abra a aba Actions do repositório.
2. Selecione **REV 0.5 — Android AR APK**.
3. Use **Run workflow** na branch `rev/rev-0.5-auto-ar-android-build`.
4. Aguarde o job **Generate AR scene and build Android APK**.
5. Em uma execução bem-sucedida, abra os Artifacts e baixe `ARCombat-Android-REV-0.5`.
6. Extraia o ZIP e instale `ARCombat.apk` no Android para o teste físico.

## Falhas esperadas e diagnóstico
- `Unity license missing`: o secret `UNITY_LICENSE` não existe ou está vazio.
- Falha de ativação/licença: arquivo .ulf inválido, expirado ou indisponível para o runner; renovar a ativação e atualizar o secret.
- Falha na atribuição do ARCore loader: o pipeline para antes de compilar; verificar resolução do pacote `com.unity.xr.arcore` e XR Management.
- Falha de compilação: consultar o log do job e corrigir o erro C# ou de configuração indicado. Não considerar APK existente sem artifact gerado.

## Segurança
- Nunca enviar `.ulf`, serial, senha ou keystore para Git.
- Não colar credenciais em Issues, Pull Requests ou mensagens públicas.
- O workflow consome os três secrets de ativação Unity. Eles são injetados apenas no ambiente do job e não são gravados no repositório.
