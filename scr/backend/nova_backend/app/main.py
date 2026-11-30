from fastapi import FastAPI
from pydantic import BaseModel, Field

app = FastAPI(
    title="NOVA Backend",
    description="Local AI assistant backend",
    version="0.1.0"
)


@app.get("/")
async def root():
    return {
        "name": "NOVA",
        "status": "running"
    }


@app.get("/health")
async def health_check():
    return {
        "status": "working :)"
    }

class ChatRequest(BaseModel):
    message: str = Field(min_length=1, max_length=1000)


class ChatResponse(BaseModel):
    response: str
    status: str

@app.post("/chat", response_model=ChatResponse)
async def chat(request: ChatRequest):

    user_message = request.message

    return ChatResponse(
        response=f"NOVA received: {user_message}",
        status="success"
    )