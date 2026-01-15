# 🏠 Homesta Website - Full Stack E-Commerce Platform

Welcome to the **Homesta** project repository! This repository serves as the central hub for the entire Homesta e-commerce ecosystem, integrating frontend, backend, design, and AI components.

## 📂 Repository Structure & Branches

To maintain a clean and modular workflow, this project is divided into specialized branches, each linked to dedicated components of the system.

| Branch | Description | Tech Stack |
| :--- | :--- | :--- |
| **`main`** | Central documentation, project coordination, and orchestration. | Markdown, Configs |
| **`frontend`** | The client-side web application for customers and admins. | React.js / Next.js / Vite |
| **`backend`** | The server-side API handling business logic and databases. | ASP.NET Core (C#) / SQL Server |
| **`ui/ux`** | Design assets, prototyping, and style guides. | Figma / CSS / Design Systems |
| **`ai`** | Artificial Intelligence modules (recommendations, chatbots, etc.). | Python / ML Models |

---

## 🤖 AI Chatbot (This Branch)

This branch contains the **ChatbotNLP** - a question-answer chatbot using 5 different NLP models to classify user intents and provide responses in Arabic and English. The chatbot is specialized in answering user questions about the best places to buy electrical and home appliances.

### Models Used
- **BERT** - Transformer-based model for intent classification
- **SVM** - Support Vector Machine for text classification
- **GRU** - Gated Recurrent Unit for sequence modeling
- **RAG** - Retrieval-Augmented Generation for context-aware responses
- **LSTM** - Long Short-Term Memory for sequential data processing

### Deployment
The best-performing models (SVM, RAG) are deployed and hosted on Hugging Face Spaces:
- **RAG Model**: [https://huggingface.co/spaces/tasabehahmed/Chatbot-Bert](https://huggingface.co/spaces/tasabehahmed/Chatbot-Bert)
- **SVM Model**: [https://huggingface.co/spaces/tasabehahmed/ChatbotNLP-SVM](https://huggingface.co/spaces/tasabehahmed/ChatbotNLP-SVM)

### Tech Stack
- Python
- FastAPI
- scikit-learn
- PyTorch
- Hugging Face Transformers
- NLP preprocessing (tokenization, vectorization)

### Objectives
1. Build a domain-specific NLP chatbot specialized in answering user questions about the best places to buy electrical and home appliances.
2. Deploy a scalable chatbot API that can be easily integrated into web applications.

---

## 🚀 Getting Started

### Prerequisites
- **Git**
- **Node.js & npm** (for Frontend)
- **.NET SDK** (for Backend)
- **SQL Server** (for Database)
- **Python 3.8+** (for AI/Chatbot)

### Installation

1.  **Clone the Repository**
    ```bash
    git clone https://github.com/lamadarawsheh/HomestaFullProject.git
    cd HomestaFullProject
    ```

2.  **Checkout a Specific Component**
    To work on a specific part of the project, checkout the corresponding branch:
    ```bash
    # For Frontend work
    git checkout frontend
    
    # For Backend work
    git checkout backend
    
    # For AI/Chatbot work
    git checkout ai
    ```

3.  **For AI Branch - Install Python Dependencies**
    ```bash
    pip install -r requirements.txt
    ```

## 🛠️ Technology Stack

- **Frontend**: Responsive web design using modern JavaScript frameworks.
- **Backend**: Robust API built with ASP.NET Core.
- **Database**: SQL Server for reliable data management.
- **AI/ML**: Python-based NLP chatbot with multiple models.
- **Hosting**: MonsterASP (Production deployment) + Hugging Face Spaces (AI models).

## 🤝 Contributing

1.  Switch to the relevant branch for your feature (`frontend`, `backend`, `ai`, etc.).
2.  Create a feature branch (`git checkout -b feature/AmazingFeature`).
3.  Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4.  Push to the branch (`git push origin feature/AmazingFeature`).
5.  Open a Pull Request.

---

*Homesta Engineering Team*
