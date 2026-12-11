# Persistência de templates biométricos

Este exemplo de esquema não é uma recomendação para coletar ou persistir biometria. Antes de qualquer uso real, o controlador deve documentar a finalidade e a hipótese legal aplicável ao dado sensível, demonstrar necessidade e proporcionalidade, definir retenção por evento e implementar controles técnicos e organizacionais.

Se a persistência for aprovada, mantenha o template em formato binário (`VARBINARY(MAX)`), nunca em Base64 ou em logs. Criptografe em trânsito e em repouso com gestão separada de chaves e controle de acesso por função. O consumidor da biblioteca continua responsável pelo ciclo de vida completo dos dados.

Campos mínimos:

- `UserId`
- `ProviderKey`
- `DeviceModel`
- `TemplateFormat`
- `Template`
- `Quality`
- `IsActive`
- `CreatedAt`
- `RevokedAt`

O script base está em:

```text
sql/UserBiometricTemplates.sql
```

## Segurança e ciclo de vida

Template biométrico é dado sensível.

Recomendações:

- Não salvar imagem da digital, salvo necessidade técnica muito justificada.
- Não registrar template em log.
- O provider Mock deve ser usado por padrão em desenvolvimento e testes. Não use biometria real para teste quando dados sintéticos forem suficientes.
- O tester descarta a imagem capturada assim que recebe o evento e não a exibe.
- Não gerar, exibir, copiar ou registrar Base64. Mantenha bytes em memória apenas durante o tempo estritamente necessário.
- Criptografar em trânsito e em repouso; proteger e rotacionar chaves fora da base de dados; aplicar privilégio mínimo e registrar somente metadados de auditoria não biométricos.
- Definir prazos e eventos de eliminação para templates ativos, revogados, arquivos exportados, réplicas e backups. Revogação lógica não equivale a apagamento.
- Auditar cadastro, validação administrativa, revogação e troca de template sem copiar o conteúdo biométrico para os logs.
- Não manter histórico de templates biométricos após a finalidade cessar sem uma justificativa documentada e base legal aplicável.
- O botão de exportação do tester usa DPAPI `CurrentUser`; qualquer processo sob a mesma conta Windows pode descriptografar o arquivo. Não o compartilhe nem o use como backup. Exportação local não substitui a criptografia, gestão de chaves, autorização ou retenção exigidas para sistemas de produção.
