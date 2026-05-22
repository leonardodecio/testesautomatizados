# 🎬 Ações Disponíveis - TAMP

## 🎯 Visão Geral

O TAMP oferece **13 ações** para automação de testes web. Cada ação tem parâmetros específicos e casos de uso.

---

## 📋 Lista de Ações

### 1. Abrir Navegador (OPEN_BROWSER)

**ID:** 1

**Descrição:** Inicia uma nova sessão do navegador.

**Parâmetros:**
```json
{
  "browser": "chromium" | "firefox" | "webkit"
}
```

**Exemplos:**
```json
// Abrir Chrome/Chromium (padrão)
{"browser": "chromium"}

// Abrir Firefox
{"browser": "firefox"}

// Abrir Safari/Webkit
{"browser": "webkit"}
```

**Quando usar:** Primeiro step de um test case (opcional, pois NAVIGATE já abre o browser automaticamente).

---

### 2. Navegar (NAVIGATE)

**ID:** 2

**Descrição:** Navega para uma URL específica.

**Parâmetros:**
```json
{
  "url": "https://..."
}
```

**Exemplos:**
```json
// Acessar Google
{"url": "https://www.google.com"}

// Acessar sistema interno
{"url": "https://sistema.empresa.com.br/login"}

// Localhost
{"url": "http://localhost:3000"}
```

**Timeout:** 60 segundos para navegação + 30 segundos para network idle

**Quando usar:** Sempre que precisar acessar ou trocar de página.

---

### 3. Clicar (CLICK)

**ID:** 3

**Descrição:** Clica em um elemento da página.

**Parâmetros:**
```json
{
  "selector": "seletor CSS ou texto"
}
```

**Exemplos:**
```json
// Clicar em botão por ID
{"selector": "#btnLogin"}

// Clicar em link por texto
{"selector": "text=Cadastrar"}

// Clicar em botão por classe
{"selector": ".btn-primary"}

// Clicar em elemento por name
{"selector": "[name='submitBtn']"}

// Clicar em elemento específico
{"selector": "button:has-text('Enviar')"}
```

**Timeout:** 30 segundos

**Quando usar:** Clicar em botões, links, elementos interativos.

---

### 4. Preencher (FILL)

**ID:** 4

**Descrição:** Preenche um campo de texto com um valor.

**Parâmetros:**
```json
{
  "selector": "seletor do campo",
  "value": "texto a preencher"
}
```

**Exemplos:**
```json
// Preencher campo de email
{"selector": "#email", "value": "usuario@email.com"}

// Preencher senha
{"selector": "[name='password']", "value": "senha123"}

// Preencher textarea
{"selector": "#observacoes", "value": "Texto de exemplo"}

// Preencher campo numérico
{"selector": "#idade", "value": "25"}
```

**Timeout:** 30 segundos

**Comportamento:** Limpa o campo antes de preencher (comportamento padrão do Playwright).

**Quando usar:** Preencher formulários, campos de busca, inputs em geral.

---

### 5. Selecionar (SELECT)

**ID:** 5

**Descrição:** Seleciona uma opção em um dropdown/select.

**Parâmetros:**
```json
{
  "selector": "seletor do select",
  "value": "valor ou texto da opção"
}
```

**Exemplos:**
```json
// Selecionar por valor
{"selector": "#estado", "value": "SP"}

// Selecionar por texto visível
{"selector": "#pais", "value": "Brasil"}

// Selecionar por index (0-based)
{"selector": "#categoria", "value": "2"}
```

**Timeout:** 30 segundos

**Quando usar:** Selecionar opções em dropdowns (\<select\>).

---

### 6. Marcar (CHECK)

**ID:** 6

**Descrição:** Marca um checkbox.

**Parâmetros:**
```json
{
  "selector": "seletor do checkbox"
}
```

**Exemplos:**
```json
// Marcar aceite de termos
{"selector": "#aceiteTermos"}

// Marcar checkbox por name
{"selector": "[name='newsletter']"}

// Marcar por label
{"selector": "text=Aceito receber emails"}
```

**Timeout:** 30 segundos

**Comportamento:** Se já estiver marcado, não faz nada.

**Quando usar:** Marcar checkboxes, aceitar termos, selecionar opções.

---

### 7. Desmarcar (UNCHECK)

**ID:** 7

**Descrição:** Desmarca um checkbox.

**Parâmetros:**
```json
{
  "selector": "seletor do checkbox"
}
```

**Exemplos:**
```json
// Desmarcar notificações
{"selector": "#notificacoes"}

// Desmarcar por name
{"selector": "[name='marketing']"}
```

**Timeout:** 30 segundos

**Comportamento:** Se já estiver desmarcado, não faz nada.

**Quando usar:** Desmarcar checkboxes previamente marcados.

---

### 8. Verificar Texto (VERIFY_TEXT)

**ID:** 8

**Descrição:** Valida se um elemento contém um texto específico.

**Parâmetros:**
```json
{
  "selector": "seletor do elemento",
  "text": "texto esperado (partial match)"
}
```

**Exemplos:**
```json
// Verificar mensagem de sucesso
{"selector": ".alert-success", "text": "Login realizado com sucesso"}

// Verificar título da página
{"selector": "h1", "text": "Dashboard"}

// Verificar texto parcial
{"selector": "#mensagem", "text": "Bem-vindo"}

// Verificar múltiplos elementos
{"selector": ".item-name >> nth=0", "text": "Produto 1"}
```

**Timeout:** 30 segundos

**Comportamento:** Usa `contains()` - texto esperado pode ser parte do texto do elemento.

**Quando usar:** Validar mensagens, títulos, conteúdo de elementos.

---

### 9. Verificar Visibilidade (VERIFY_VISIBLE)

**ID:** 9

**Descrição:** Valida se um elemento está visível na página.

**Parâmetros:**
```json
{
  "selector": "seletor do elemento"
}
```

**Exemplos:**
```json
// Verificar se campo está visível
{"selector": "#nome"}

// Verificar se modal apareceu
{"selector": ".modal-dialog"}

// Verificar botão por texto
{"selector": "text=Salvar"}

// Verificar elemento específico
{"selector": "button.primary >> visible=true"}
```

**Timeout:** 30 segundos

**Comportamento:** Elemento deve estar visível (não `display:none`, não `visibility:hidden`, não `opacity:0`).

**Quando usar:** Validar que elementos aparecem após ações (modals, mensagens, campos condicionais).

---

### 10. Aguardar (WAIT)

**ID:** 10

**Descrição:** Pausa a execução por um tempo determinado.

**Parâmetros:**
```json
{
  "ms": tempo_em_milissegundos
}
```

**Exemplos:**
```json
// Aguardar 3 segundos
{"ms": "3000"}

// Aguardar 5 segundos
{"ms": "5000"}

// Aguardar 500ms
{"ms": "500"}

// Aguardar 1 minuto
{"ms": "60000"}
```

**Quando usar:**
- Após navegação (aguardar carregamento)
- Após cliques que acionam animações
- Processos assíncronos conhecidos
- **⚠️ Evite usar Wait desnecessariamente!** Prefira verificar elementos visíveis.

**Dica:** Use VERIFY_VISIBLE ao invés de WAIT sempre que possível (mais confiável).

---

### 11. Enviar Arquivo (UPLOAD_FILE)

**ID:** 11

**Descrição:** Faz upload de um arquivo através de um input file.

**Parâmetros:**
```json
{
  "selector": "seletor do input[type=file]",
  "file": "caminho/do/arquivo"
}
```

**Exemplos:**
```json
// Upload de imagem
{"selector": "#upload", "file": "C:\\docs\\foto.jpg"}

// Upload de PDF
{"selector": "[type='file']", "file": "C:\\documentos\\contrato.pdf"}

// Upload de Excel
{"selector": "#importar", "file": "C:\\planilhas\\dados.xlsx"}

// Caminho relativo (se aplicável)
{"selector": "#anexo", "file": "./files/documento.pdf"}
```

**⚠️ Importante:**
- Use caminhos absolutos
- Em Windows, escape barras: `\\` (ou use barras normais: `/`)
- Arquivo deve existir no servidor que executa o teste

**Quando usar:** Upload de anexos, importação de arquivos, envio de documentos.

---

### 12. Trocar Frame (SWITCH_FRAME)

**ID:** 12

**Descrição:** Muda o contexto para um iframe específico.

**Parâmetros:**
```json
{
  "frame": "nome ou seletor do iframe"
}
```

**Exemplos:**
```json
// Trocar para iframe por name
{"frame": "mainFrame"}

// Trocar para iframe por ID
{"frame": "frameConteudo"}

// Trocar para primeiro iframe
{"frame": "iframe >> nth=0"}
```

**⚠️ Limitação Atual:**
A implementação atual não persiste o contexto do frame entre steps. Planejado para melhoria.

**Quando usar:** Interagir com elementos dentro de iframes.

**Workaround:** Use seletores de frame inline:
```json
// Clicar em elemento dentro de iframe
{"selector": "iframe[name='content'] >> #botao"}
```

---

### 13. Script Customizado (CUSTOM)

**ID:** 13

**Descrição:** Executa código JavaScript personalizado na página.

**Parâmetros:**
```json
{
  "script": "código JavaScript"
}
```

**Exemplos:**
```json
// Rolar página até o fim
{"script": "window.scrollTo(0, document.body.scrollHeight)"}

// Obter título da página
{"script": "return document.title"}

// Clicar via JavaScript (útil para elementos ocultos)
{"script": "document.querySelector('#btnOculto').click()"}

// Definir valor de campo (bypass validação)
{"script": "document.querySelector('#campoReadonly').value = 'Novo Valor'"}

// Remover atributo disabled
{"script": "document.querySelector('#btnDisabled').removeAttribute('disabled')"}

// Trigger evento customizado
{"script": "document.querySelector('#elemento').dispatchEvent(new Event('change'))"}
```

**⚠️ Cuidado:**
- Use com moderação (dificulta debug)
- Prefira ações nativas quando possível
- Script deve ser JavaScript válido

**Quando usar:**
- Situações não cobertas por ações padrão
- Elementos não interativos via Playwright
- Workarounds temporários
- Manipulação avançada do DOM

---

## 📊 Tabela Resumo

| ID | Ação | Requer Elemento? | Timeout | Uso Principal |
|----|------|------------------|---------|---------------|
| 1  | OPEN_BROWSER | ❌ | - | Iniciar browser |
| 2  | NAVIGATE | ❌ | 60s + 30s | Acessar URLs |
| 3  | CLICK | ✅ | 30s | Clicar em elementos |
| 4  | FILL | ✅ | 30s | Preencher campos |
| 5  | SELECT | ✅ | 30s | Dropdowns |
| 6  | CHECK | ✅ | 30s | Marcar checkboxes |
| 7  | UNCHECK | ✅ | 30s | Desmarcar checkboxes |
| 8  | VERIFY_TEXT | ✅ | 30s | Validar conteúdo |
| 9  | VERIFY_VISIBLE | ✅ | 30s | Validar visibilidade |
| 10 | WAIT | ❌ | - | Aguardar tempo |
| 11 | UPLOAD_FILE | ✅ | 30s | Upload de arquivos |
| 12 | SWITCH_FRAME | ❌ | 30s | Trocar para iframe |
| 13 | CUSTOM | ❌ | 30s | Script JavaScript |

---

## 🎯 Seletores Suportados

### Por ID
```json
{"selector": "#elementoId"}
```

### Por Classe CSS
```json
{"selector": ".classe"}
{"selector": ".classe1.classe2"}
```

### Por Tag
```json
{"selector": "button"}
{"selector": "input[type='text']"}
```

### Por Atributo
```json
{"selector": "[name='campo']"}
{"selector": "[data-testid='submit']"}
```

### Por Texto
```json
{"selector": "text=Texto Exato"}
{"selector": "text='Texto com espaço'"}
```

### Combinações
```json
{"selector": "button.primary"}
{"selector": "div#content > p"}
{"selector": "ul li:nth-child(2)"}
```

### Playwright-Specific
```json
{"selector": "button:has-text('Enviar')"}
{"selector": "div >> text=Conteúdo"}
{"selector": "iframe >> #elemento"}
```

---

## 💡 Boas Práticas

### ✅ Faça

- Use IDs sempre que possível (mais rápido e específico)
- Adicione descrições claras nos steps
- Verifique resultados após ações importantes
- Use VERIFY_VISIBLE ao invés de WAIT quando possível
- Mantenha JSON válido (aspas duplas)

### ❌ Evite

- Seletores XPath complexos (frágeis)
- WAIT desnecessários (tornam testes lentos)
- CUSTOM para ações que têm ação nativa
- Hardcoded sleeps longos
- Seletores baseados em texto que muda

---

## 🔍 Exemplos Práticos

### Exemplo 1: Login Básico

```
1. NAVIGATE → {"url": "https://app.com/login"}
2. FILL → {"selector": "#email", "value": "user@test.com"}
3. FILL → {"selector": "#password", "value": "pass123"}
4. CLICK → {"selector": "#btnLogin"}
5. VERIFY_TEXT → {"selector": "h1", "text": "Dashboard"}
```

### Exemplo 2: Formulário com Dropdown

```
1. NAVIGATE → {"url": "https://app.com/cadastro"}
2. FILL → {"selector": "#nome", "value": "João Silva"}
3. SELECT → {"selector": "#estado", "value": "SP"}
4. CHECK → {"selector": "#termos"}
5. CLICK → {"selector": "button[type='submit']"}
6. VERIFY_VISIBLE → {"selector": ".success-message"}
```

### Exemplo 3: Upload de Arquivo

```
1. NAVIGATE → {"url": "https://app.com/upload"}
2. UPLOAD_FILE → {"selector": "#arquivo", "file": "C:\\docs\\relatorio.pdf"}
3. WAIT → {"ms": "2000"}
4. CLICK → {"selector": "#btnEnviar"}
5. VERIFY_TEXT → {"selector": ".status", "text": "Upload concluído"}
```

### Exemplo 4: Validação de Erro

```
1. NAVIGATE → {"url": "https://app.com/login"}
2. CLICK → {"selector": "#btnLogin"}
3. VERIFY_VISIBLE → {"selector": ".error-message"}
4. VERIFY_TEXT → {"selector": ".error-message", "text": "Campo obrigatório"}
```

---

## 🐛 Troubleshooting

### Erro: Timeout waiting for selector

**Causa:** Elemento não encontrado em 30 segundos.

**Soluções:**
- Verifique seletor no DevTools
- Aguarde página carregar (WAIT ou VERIFY_VISIBLE)
- Use seletor alternativo (texto, classe, etc.)

### Erro: Element is not visible

**Causa:** Elemento existe mas está oculto.

**Soluções:**
- Verifique CSS (display, visibility, opacity)
- Abra modals/tabs necessários primeiro
- Use CUSTOM script para forçar clique

### Erro: Navigation failed

**Causa:** URL inválida ou site fora do ar.

**Soluções:**
- Valide URL manualmente
- Verifique conectividade
- Aumente timeout (não possível no MVP)

---

**Próximos passos:** [Casos de Teste](Casos-de-Teste.md) | [Voltar ao Início](../Home.md)
