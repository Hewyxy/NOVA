async def process_message(message: str) -> str:
    if not message.strip():
        raise ValueError("Message cannot be empty")
    return f"NOVA received: {message}"