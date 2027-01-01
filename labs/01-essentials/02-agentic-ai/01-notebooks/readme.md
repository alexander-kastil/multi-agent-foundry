# Agentic AI Concepts

| Lab                                                                 | Time in Minutes |
| ------------------------------------------------------------------- | --------------- |
| [Agentic RAG (Retrieval-Augmented Generation)](./agentic-rag.ipynb) | 45              |
| [Deep Reasoning with Large Language Models](./deep-reasoning.ipynb) | 45              |
| [ReAct Framework: Reasoning and Acting](./react-framework.ipynb)    | 45              |
| **Total:**                                                          | **135**         |

## Configuration and Setup

- [requirements.txt](./requirements.txt) - Python dependencies
- [.env.example](./.env.example) - Environment configuration template

```bash
# Create virtual environment
python3 -m venv .venv

# Activate virtual environment
source .venv/bin/activate  # On Windows: .venv\Scripts\activate

# Install dependencies
pip install -r requirements.txt

# Configure environment
cp .env.example .env
# Edit .env with your credentials

# Launch Jupyter
jupyter notebook
```
