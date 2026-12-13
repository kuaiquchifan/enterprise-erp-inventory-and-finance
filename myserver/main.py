from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from myserver.api.routes.auth import router as auth_router
app = FastAPI(
    title="My FastAPI Project",
    description="FastAPI Financial ERP Backend API",
    version="1.0.0"
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=[
        "http://localhost:5173",
        "http://127.0.0.1:5173",
    ], 
    allow_credentials=True,
    allow_methods=["*"],  # 允许所有方法
    allow_headers=["*"],  # 允许所有头
)



app.include_router(auth_router)

@app.get("/")
def read_root():
    return {"Hello": "World","status": "online", "message": "financial erp API is running"}