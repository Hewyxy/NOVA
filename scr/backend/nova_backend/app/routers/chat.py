from fastapi import APIRouter, HTTPException

from app.schemas.chat import ChatRequest, ChatResponse
from app.services.chat_service import process_message


router = APIRouter()


@router.post("/chat", response_model=ChatResponse)
async def chat(request: ChatRequest):
    try:
        response = await process_message(request.message)

        return ChatResponse(
            response=response,
            status="success"
        )

    except ValueError as error:
        raise HTTPException(
            status_code=400,
            detail=str(error)
        )