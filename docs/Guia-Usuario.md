# 📖 Guia do Usuário - TAMP

## 🎯 Introdução

Bem-vindo ao TAMP! Este guia vai te ensinar a usar a plataforma para criar e executar testes automatizados sem precisar programar.

## 🚀 Primeiros Passos

### Acessando a Aplicação

1. Abra o navegador
2. Acesse: `http://localhost:5173`
3. Você verá o dashboard principal

### Navegação Principal

- **🏠 Dashboard** - Visão geral do sistema
- **📄 Casos de Teste** - Gerenciar casos de teste
- **🎬 Cenários** - Agrupar casos de teste
- **📦 Page Objects** - Gerenciar páginas e elementos
- **📊 Execuções** - Histórico de testes executados

---

## 📦 Page Objects

### O que são Page Objects?

Page Objects representam **páginas da aplicação** que você quer testar. Cada página contém **elementos** (botões, campos, etc.) que seus testes vão usar.

### Criar um Page Object

1. Navegue para **Page Objects**
2. Clique em **"Novo Page Object"**
3. Preencha:
   - **Nome:** Ex: "Página de Login"
   - **URL:** Ex: "https://meusite.com/login"
4. Clique em **Salvar**

### Adicionar Elementos

Depois de criar a página:

1. Clique no **nome da página**
2. Role até **"Elementos"**
3. Clique em **"Adicionar Elemento"**
4. Preencha:
   - **Nome:** Ex: "Campo Email"
   - **Tipo:** Input, Button, Link, etc.
   - **Seletores:**
     - **ID:** `#email` (preferencial)
     - **CSS:** `.login-form input[name='email']`
     - **XPath:** `//input[@id='email']`
5. Clique em **Salvar Elemento**

**💡 Dica:** Adicione múltiplos seletores. O sistema tenta ID primeiro, depois CSS, depois XPath.

---

## 📄 Casos de Teste

### O que é um Caso de Teste?

Um caso de teste é uma **sequência de passos** que valida uma funcionalidade específica.

### Criar um Caso de Teste

1. Navegue para **Casos de Teste**
2. Clique em **"Novo Caso de Teste"**
3. Preencha:
   - **Nome:** Ex: "Login com Sucesso"
   - **Descrição:** Descreva o objetivo
4. Clique em **Salvar**

### Adicionar Steps (Passos)

1. No caso de teste criado, vá para **"Steps"**
2. Clique em **"Adicionar Step"**
3. Selecione:
   - **Ação:** Navigate, Click, Fill, Verify, Wait
   - **Page Object:** Selecione a página
   - **Elemento:** Selecione o elemento (quando aplicável)
   - **Parâmetros:** Valores necessários (ex: texto para preencher)
4. Clique em **Salvar Step**
5. Repita para adicionar mais steps

### Exemplo Prático: Login

```
Step 1: Navigate → Página de Login
Step 2: Fill → Campo Email → "user@example.com"
Step 3: Fill → Campo Senha → "senha123"
Step 4: Click → Botão Entrar
Step 5: Verify → Mensagem Bem-vindo → "Bem-vindo"
```

### Reordenar Steps

- Use **drag-and-drop** nos ícones ☰ para reordenar
- Os números atualizam automaticamente

---

## ▶️ Executar Testes

### Executar Caso de Teste Individual

1. Na lista de **Casos de Teste**
2. Clique no botão **▶️ Executar**
3. Aguarde a execução
4. Veja o resultado (✅ Sucesso ou ❌ Falha)

### Ver Evidências

1. Vá para **Execuções**
2. Clique na execução desejada
3. Veja os **screenshots** de cada step
4. Veja o **status** de cada passo

---

## 🎬 Cenários de Teste

### O que é um Cenário?

Cenário agrupa **múltiplos casos de teste** para execução em massa.

### Criar um Cenário

1. Navegue para **Cenários**
2. Clique em **"Novo Cenário"**
3. Preencha:
   - **Nome:** Ex: "Regressão - Módulo Vendas"
   - **Descrição:** Objetivo do cenário

### Adicionar Casos de Teste

#### Método 1: Drag-and-Drop
1. Arraste casos da lista **"Disponíveis"**
2. Solte na lista **"Selecionados"**
3. Reordene conforme necessário

#### Método 2: Busca e Adicionar
1. Use o filtro para buscar
2. Clique em **"Adicionar"**

### Executar Cenário

1. Na lista de **Cenários**
2. Clique em **▶️ Executar**
3. O sistema executa **todos os casos** na ordem
4. Browser context é **compartilhado** entre casos
5. Se configurado, para no primeiro erro

---

## 📊 Histórico de Execuções

### Visualizar Execuções

1. Navegue para **Execuções**
2. Veja a lista de todas as execuções
3. Filtre por data, status, etc.

### Detalhes da Execução

Clique em uma execução para ver:
- **Status geral**
- **Data/hora** de início e fim
- **Duração**
- **Screenshots** de cada step
- **Mensagens de erro** (se houver)

---

## 💡 Boas Práticas

### Nomenclatura
- ✅ Nomes descritivos: "Login com Credenciais Válidas"
- ❌ Nomes genéricos: "Teste 1"

### Organização
- ✅ Agrupe casos relacionados em cenários
- ✅ Use prefixos: "Cadastro - ", "Consulta - "
- ✅ Mantenha descrições atualizadas

### Seletores
- ✅ Sempre adicione ID quando possível (mais estável)
- ✅ Use classes CSS específicas
- ⚠️ XPath como última opção (mais frágil)

### Testes
- ✅ Um objetivo por caso de teste
- ✅ Steps claros e sequenciais
- ❌ Casos muito longos (dificulta debug)

### Manutenção
- 🔄 Revise casos periodicamente
- 🗑️ Delete casos obsoletos
- ✏️ Atualize quando UI mudar

---

## ❓ Perguntas Frequentes

### Como testar campos dinâmicos?

Use múltiplos seletores. Se ID muda, o sistema tenta CSS, depois XPath.

### Posso testar aplicações diferentes?

Sim! Crie Page Objects para cada aplicação. O sistema é agnóstico.

### Como lidar com popups?

(Funcionalidade planejada para Fase 3)

### Posso usar dados variáveis (CSV)?

(Funcionalidade planejada para Fase 3 - Test Data Manager)

### Como exportar relatórios?

(Funcionalidade planejada para Fase 4)

---

## 🆘 Precisa de Ajuda?

- 📖 [Troubleshooting](Troubleshooting.md) - Problemas comuns
- 🏗️ [Arquitetura](architecture/Arquitetura.md) - Entenda como funciona
- 📞 Entre em contato com a equipe de desenvolvimento

---

**Próximos passos:** [Casos de Teste](features/Casos-de-Teste.md) | [Voltar ao Início](Home.md)
