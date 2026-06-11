# BasicCalculator

Calculadora aritmética simples em C# com testes unitários e integração contínua via GitHub Actions.

## Sobre o projeto

A biblioteca `BasicCalculator` expõe a classe `ArithmeticCalculator` com operações básicas sobre inteiros:

- Soma
- Subtração
- Multiplicação
- Divisão (com validação de divisão por zero)

Os testes estão no projeto `BasicCalculator.Tests`, usando xUnit.

## Estrutura

```text
src/BasicCalculator/          # Biblioteca principal
tests/BasicCalculator.Tests/  # Testes unitários
.github/workflows/ci.yml      # Pipeline de CI
```

## CI/CD

A cada push ou pull request, o GitHub Actions executa build e testes em:

| Sistemas operacionais | Versões do .NET |
|-----------------------|-----------------|
| Ubuntu                | 8.0.x           |
| macOS                 | 8.0.x           |
| Windows               | 8.0.x           |
| Ubuntu                | 9.0.x           |
| macOS                 | 9.0.x           |
| Windows               | 9.0.x           |

O workflow está definido em [`.github/workflows/ci.yml`](.github/workflows/ci.yml).
