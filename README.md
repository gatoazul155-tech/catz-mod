# 🐱 CatzMod

Mod de Among Us para o CatzLauncher, baseado em **MiraAPI**.

## Funcionalidades

### Votos Mínimos
Ao ativar a opção **"Ejetar Quem Teve Menos Votos"** no menu do host:
- Em vez de ejetar quem recebeu mais votos, ejeta quem recebeu **menos** votos.
- **Empate** no menor número → ninguém é ejetado.
- Opção **"Votos mínimos para expulsão"** (1–10): se o menor número de votos estiver abaixo desse valor, ninguém é ejetado.

## Como compilar

### Requisitos
- .NET 6 SDK
- Among Us instalado (via Steam ou Epic)

### Passos
1. Clone o repositório:
   ```
   git clone https://github.com/gatoazul155-tech/catz-mod
   cd catz-mod
   ```

2. Crie a pasta `libs/` e copie as DLLs de Among Us:
   ```
   mkdir libs
   ```
   Copie de `Among Us\Among Us_Data\Managed\`:
   - `Assembly-CSharp.dll`
   - `Assembly-CSharp-firstpass.dll`
   - `UnityEngine.dll`
   - `UnityEngine.CoreModule.dll`
   - `UnityEngine.AudioModule.dll`

   Copie de `Among Us\BepInEx\core\`:
   - `Il2Cppcorlib.dll`

3. Compile:
   ```
   dotnet build -c Release
   ```

4. Copie o DLL gerado para os plugins do BepInEx:
   ```
   copy bin\Release\net6.0\CatzMod.dll "C:\Program Files (x86)\Steam\steamapps\common\Among Us\BepInEx\plugins\CatzMod\"
   ```

## Dependências
- [MiraAPI](https://github.com/All-Of-Us-Mods/MiraAPI) (LGPL-2.1)
- [BepInEx](https://github.com/BepInEx/BepInEx) (LGPL-2.1)
- [Reactor](https://github.com/NuclearPowered/Reactor) (GPL-3.0)

## Aviso
Este mod é feito por fãs e não é afiliado à Innersloth.  
Exibe o selo de mod durante o gameplay conforme a política de mods da Innersloth.
