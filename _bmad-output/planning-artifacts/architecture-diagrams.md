# TAMP - Diagramas Arquiteturais
**Test Automation Management Platform**

Data: 2026-05-19
Autor: Ldecio

---

## 📐 Diagrama 1: Arquitetura em Camadas (5-Tier)

```mermaid
flowchart TB
    subgraph presentation["🖥️ PRESENTATION LAYER (Web UI)"]
        direction LR
        ui1["Page Object Designer"]
        ui2["Test Case Builder"]
        ui3["Execution Manager"]
        ui4["Dashboard & Reports"]
        ui5["Test Data Manager"]
    end
    
    subgraph application["⚙️ APPLICATION/API LAYER (C# Backend)"]
        direction LR
        api1["REST API Controllers"]
        api2["Business Logic Services"]
        api3["Test Orchestration Service"]
        api4["Evidence Collection Service"]
    end
    
    subgraph abstraction["🔄 ABSTRACTION LAYER (Core Innovation)"]
        direction LR
        abs1["Action Abstraction"]
        abs2["Selector Strategy"]
        abs3["Page Object Repository"]
        abs4["Test Step Interpreter"]
    end
    
    subgraph execution["▶️ EXECUTION LAYER (Playwright)"]
        direction LR
        exec1["Playwright C# Runner"]
        exec2["Browser Manager"]
        exec3["Context Isolation"]
        exec4["Iframe/Popup Handler"]
    end
    
    subgraph data["💾 DATA LAYER (SQL Server)"]
        direction LR
        db1[("Projects & Systems")]
        db2[("Test Cases & Steps")]
        db3[("Executions & Results")]
        db4[("Evidence Storage")]
        db5[("Test Data Sets")]
    end
    
    presentation --> application
    application --> abstraction
    abstraction --> execution
    execution --> data
    application --> data
    
    style presentation fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style application fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style abstraction fill:#f3e5f5,stroke:#7b1fa2,stroke-width:3px
    style execution fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
    style data fill:#fce4ec,stroke:#c2185b,stroke-width:2px
```

---

## 🏗️ Diagrama 2: Componentes Principais e Fluxos

```mermaid
flowchart LR
    subgraph users["👥 Usuários"]
        qa["QA Não-Técnico"]
        dev["Desenvolvedor"]
        manager["Gerente/Auditor"]
    end
    
    subgraph ui["Interface Web"]
        pod["Page Object<br/>Designer"]
        tcb["Test Case<br/>Builder"]
        tdm["Test Data<br/>Manager"]
        exec["Execution<br/>Manager"]
        dash["Dashboard"]
    end
    
    subgraph core["Core Engine"]
        interp["Test Step<br/>Interpreter"]
        selector["Multi-Fallback<br/>Selector Strategy"]
        evidence["Evidence<br/>Collector"]
    end
    
    subgraph runner["Playwright Runner"]
        headed["Headed Mode<br/>(Screenshots)"]
        headless["Headless Mode<br/>(Logs)"]
    end
    
    subgraph storage["Armazenamento"]
        sqldb[("SQL Server")]
        files["File System<br/>(opcional)"]
    end
    
    subgraph target["Sistemas Alvo"]
        app1["Sistema Web 1"]
        app2["Sistema Web 2"]
        appN["Sistema Web N"]
    end
    
    qa -->|Define Elementos| pod
    qa -->|Monta Testes Visuais| tcb
    qa -->|Importa Massa CSV| tdm
    qa -->|Executa Testes| exec
    
    dev -->|Scripts Complexos| tcb
    dev -->|Custom C# Code| interp
    
    manager -->|Visualiza Resultados| dash
    
    pod -->|Page Objects| sqldb
    tcb -->|Test Cases| interp
    tdm -->|Test Data| sqldb
    
    interp -->|Traduz Steps| selector
    selector -->|Localiza Elementos| runner
    
    exec -->|Dispara| runner
    runner -->|Testa| target
    
    runner -->|Captura| evidence
    evidence -->|Armazena| sqldb
    evidence -->|Screenshots| files
    
    sqldb -->|Resultados| dash
    
    style users fill:#ffe0b2,stroke:#ef6c00,stroke-width:2px
    style ui fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style core fill:#f3e5f5,stroke:#7b1fa2,stroke-width:3px
    style runner fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
    style storage fill:#fce4ec,stroke:#c2185b,stroke-width:2px
    style target fill:#fff9c4,stroke:#f57f17,stroke-width:2px
```

---

## 🔄 Diagrama 3: Fluxo de Execução de Teste

```mermaid
flowchart TD
    start(["⏱️ Início:<br/>Usuário clica 'Run Test'"])
    
    load["📥 Carregar Test Case<br/>do SQL Server"]
    loadData{"📊 Tem<br/>Test Data?"}
    getData["🔄 Carregar Dataset<br/>e interpolar variáveis"]
    
    initBrowser["🌐 Inicializar Browser<br/>(Headed ou Headless)"]
    
    loopStart{"🔁 Próximo Step?"}
    
    interpret["🔍 Interpretar Step<br/>(Ação + Elemento)"]
    
    locate["🎯 Localizar Elemento<br/>Multi-Fallback Strategy"]
    locateSuccess{"✅ Encontrado?"}
    
    retry["🔄 Retry Logic<br/>(opcional)"]
    
    execute["⚡ Executar Ação Playwright<br/>(Click, Fill, etc)"]
    executeSuccess{"✅ Sucesso?"}
    
    captureEvidence{"📸 Modo?"}
    screenshot["📷 Capturar Screenshot"]
    log["📝 Gravar Log JSON"]
    
    saveStep["💾 Salvar Step Result<br/>em SQL Server"]
    
    loopEnd{"🔁 Mais Steps?"}
    
    closeBrowser["🔒 Fechar Browser"]
    
    calcStatus["📊 Calcular Status Final<br/>(Success/Failed)"]
    
    saveExecution["💾 Salvar Test Execution<br/>em SQL Server"]
    
    notify["🔔 Notificar Usuário<br/>(SignalR Real-Time)"]
    
    endNode(["✅ Fim:<br/>Teste Completo"])
    
    error["❌ Erro:<br/>Capturar Stack Trace"]
    failExecution["💾 Marcar Execution<br/>como Failed"]
    
    start --> load
    load --> loadData
    loadData -->|Sim| getData
    loadData -->|Não| initBrowser
    getData --> initBrowser
    
    initBrowser --> loopStart
    loopStart -->|Sim| interpret
    loopStart -->|Não| closeBrowser
    
    interpret --> locate
    locate --> locateSuccess
    
    locateSuccess -->|Não| retry
    retry --> locateSuccess
    locateSuccess -->|Falhou 3x| error
    locateSuccess -->|Sim| execute
    
    execute --> executeSuccess
    executeSuccess -->|Não| error
    executeSuccess -->|Sim| captureEvidence
    
    captureEvidence -->|Headed| screenshot
    captureEvidence -->|Headless| log
    
    screenshot --> saveStep
    log --> saveStep
    
    saveStep --> loopEnd
    loopEnd -->|Sim| loopStart
    loopEnd -->|Não| closeBrowser
    
    error --> saveStep
    
    closeBrowser --> calcStatus
    calcStatus --> saveExecution
    saveExecution --> notify
    notify --> endNode
    
    style start fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px
    style endNode fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px
    style error fill:#ffcdd2,stroke:#c62828,stroke-width:2px
    style captureEvidence fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style locate fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px
    style execute fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
```

---

## 🗄️ Diagrama 4: Modelo de Dados (Entidades Principais)

```mermaid
erDiagram
    PROJECT ||--o{ SYSTEM : contains
    SYSTEM ||--o{ PAGE_OBJECT : has
    SYSTEM ||--o{ TEST_CASE : "tests"
    
    PAGE_OBJECT ||--o{ ELEMENT : contains
    
    ELEMENT ||--o{ SELECTOR_STRATEGY : "has multiple"
    
    TEST_CASE ||--o{ TEST_STEP : contains
    TEST_CASE ||--o{ TEST_EXECUTION : "executed as"
    TEST_CASE }o--o| TEST_DATA_SET : "uses"
    
    TEST_STEP }o--o| ELEMENT : references
    TEST_STEP }o--o| ACTION_TYPE : "performs"
    TEST_STEP }o--o| COMPOSITE_ACTION : "or executes"
    
    TEST_EXECUTION ||--o{ STEP_RESULT : contains
    
    STEP_RESULT ||--o{ EVIDENCE : "has"
    
    TEST_DATA_SET ||--o{ TEST_DATA_ROW : contains
    
    COMPOSITE_ACTION ||--o{ COMPOSITE_STEP : "composed of"
    COMPOSITE_STEP }o--|| TEST_STEP : "references"
    
    PROJECT {
        int id PK
        string name
        string description
        datetime created_at
    }
    
    SYSTEM {
        int id PK
        int project_id FK
        string name
        string base_url
        string description
    }
    
    PAGE_OBJECT {
        int id PK
        int system_id FK
        string name
        string description
        string url_pattern
    }
    
    ELEMENT {
        int id PK
        int page_object_id FK
        string name
        string description
        string element_type
    }
    
    SELECTOR_STRATEGY {
        int id PK
        int element_id FK
        string strategy_type
        string selector_value
        int priority
    }
    
    TEST_CASE {
        int id PK
        int system_id FK
        int test_data_set_id FK
        string name
        string description
        boolean is_active
    }
    
    TEST_STEP {
        int id PK
        int test_case_id FK
        int element_id FK
        int action_type_id FK
        int composite_action_id FK
        int sequence_order
        string parameters
    }
    
    ACTION_TYPE {
        int id PK
        string name
        string code
        string description
    }
    
    COMPOSITE_ACTION {
        int id PK
        string name
        string description
    }
    
    COMPOSITE_STEP {
        int id PK
        int composite_action_id FK
        int test_step_id FK
        int sequence_order
    }
    
    TEST_EXECUTION {
        int id PK
        int test_case_id FK
        datetime started_at
        datetime finished_at
        string status
        string execution_mode
        string browser_type
    }
    
    STEP_RESULT {
        int id PK
        int test_execution_id FK
        int test_step_id FK
        string status
        string error_message
        string stack_trace
        int duration_ms
    }
    
    EVIDENCE {
        int id PK
        int step_result_id FK
        string evidence_type
        string file_path
        string base64_data
        datetime captured_at
    }
    
    TEST_DATA_SET {
        int id PK
        string name
        string description
    }
    
    TEST_DATA_ROW {
        int id PK
        int test_data_set_id FK
        string data_json
        int row_number
    }
```

---

## 🎯 Diagrama 5: Selector Strategy Multi-Fallback

```mermaid
flowchart TD
    start(["🎯 Localizar Elemento:<br/>txtUsername"])
    
    loadStrategies["📥 Carregar todas<br/>Selector Strategies<br/>ordenadas por prioridade"]
    
    tryNext{"🔄 Próxima<br/>Strategy?"}
    
    strat1["🔍 Tentar Strategy 1:<br/>data-testid='username'"]
    strat2["🔍 Tentar Strategy 2:<br/>id='txtUsername'"]
    strat3["🔍 Tentar Strategy 3:<br/>CSS: input[name='user']"]
    strat4["🔍 Tentar Strategy 4:<br/>XPath: //input[@type='text']"]
    strat5["🔍 Tentar Strategy 5:<br/>Text: 'Nome de usuário'"]
    
    found{"✅ Encontrado?"}
    
    returnElement["✅ Retornar Elemento<br/>para execução"]
    
    throwError["❌ Throw Exception:<br/>'Elemento não encontrado<br/>após todas as strategies'"]
    
    endSuccess(["✅ Elemento Localizado"])
    endFail(["❌ Falha na Localização"])
    
    start --> loadStrategies
    loadStrategies --> tryNext
    
    tryNext -->|Strategy 1| strat1
    tryNext -->|Strategy 2| strat2
    tryNext -->|Strategy 3| strat3
    tryNext -->|Strategy 4| strat4
    tryNext -->|Strategy 5| strat5
    tryNext -->|Nenhuma restante| throwError
    
    strat1 --> found
    strat2 --> found
    strat3 --> found
    strat4 --> found
    strat5 --> found
    
    found -->|Sim| returnElement
    found -->|Não| tryNext
    
    returnElement --> endSuccess
    throwError --> endFail
    
    style start fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style endSuccess fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px
    style endFail fill:#ffcdd2,stroke:#c62828,stroke-width:2px
    style found fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style strat1 fill:#f3e5f5,stroke:#7b1fa2,stroke-width:1px
    style strat2 fill:#f3e5f5,stroke:#7b1fa2,stroke-width:1px
    style strat3 fill:#f3e5f5,stroke:#7b1fa2,stroke-width:1px
    style strat4 fill:#f3e5f5,stroke:#7b1fa2,stroke-width:1px
    style strat5 fill:#f3e5f5,stroke:#7b1fa2,stroke-width:1px
```

---

## 🧩 Diagrama 6: Composite Actions (Keyword-Driven)

```mermaid
flowchart LR
    subgraph definition["📝 Definição de Composite Action"]
        ca["Composite Action:<br/>'Login com Admin'"]
        
        cs1["Composite Step 1:<br/>Navigate to Login Page"]
        cs2["Composite Step 2:<br/>Fill Username"]
        cs3["Composite Step 3:<br/>Fill Password"]
        cs4["Composite Step 4:<br/>Click Login Button"]
        
        ca --> cs1
        ca --> cs2
        ca --> cs3
        ca --> cs4
    end
    
    subgraph usage["🔄 Uso em Test Case"]
        tc["Test Case:<br/>'Criar Novo Pedido'"]
        
        step1["Step 1:<br/>Execute 'Login com Admin'"]
        step2["Step 2:<br/>Click 'Novo Pedido'"]
        step3["Step 3:<br/>Fill 'Cliente'"]
        step4["Step 4:<br/>Click 'Salvar'"]
        
        tc --> step1
        tc --> step2
        tc --> step3
        tc --> step4
    end
    
    subgraph expansion["⚡ Expansão em Runtime"]
        exp["Interpreter expande<br/>Composite Action"]
        
        ex1["Execute Step 1"]
        ex2["Execute Step 2"]
        ex3["Execute Step 3"]
        ex4["Execute Step 4"]
        
        exp --> ex1
        exp --> ex2
        exp --> ex3
        exp --> ex4
    end
    
    ca -.->|Reutilização| step1
    step1 -->|Expansão| exp
    
    style definition fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style usage fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px
    style expansion fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
    style ca fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style step1 fill:#fff9c4,stroke:#f57f17,stroke-width:2px
```

---

## 🎨 Diagrama 7: Interface do Test Case Builder

```mermaid
flowchart TD
    subgraph builder["🖥️ Test Case Builder UI"]
        header["Header: Test Case Name + Description"]
        
        toolbar["Toolbar: Add Step | Save | Run | Preview"]
        
        subgraph stepList["📋 Steps List (Drag & Drop)"]
            step1["Step 1: Navigate | LoginPage | - | url: /login"]
            step2["Step 2: Fill | LoginPage.txtUsername | admin"]
            step3["Step 3: Fill | LoginPage.txtPassword | *****"]
            step4["Step 4: Click | LoginPage.btnLogin | -"]
            step5["Step 5: Verify | HomePage.lblWelcome | 'Bem-vindo'"]
        end
        
        subgraph stepEditor["✏️ Step Editor Panel"]
            select1["Select Page Object 🔽"]
            select2["Select Element 🔽"]
            select3["Select Action 🔽"]
            params["Parameters: 📝"]
            btnAdd["➕ Add Step"]
            btnUpdate["💾 Update Step"]
        end
        
        preview["👁️ Preview Panel:<br/>Generated C# Code"]
    end
    
    header --> toolbar
    toolbar --> stepList
    stepList --> stepEditor
    stepEditor --> preview
    
    step1 -.->|Edit| stepEditor
    
    style builder fill:#e1f5ff,stroke:#0288d1,stroke-width:3px
    style stepList fill:#fff,stroke:#999,stroke-width:1px
    style stepEditor fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px
    style preview fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

---

## 📊 Legenda de Cores

- 🔵 **Azul** - Camada de Apresentação / UI
- 🟠 **Laranja** - Camada de Aplicação / API
- 🟣 **Roxo** - Camada de Abstração (Core Innovation)
- 🟢 **Verde** - Camada de Execução / Sucesso
- 🔴 **Vermelho** - Camada de Dados / Erros
- 🟡 **Amarelo** - Decisões / Pontos de Atenção
