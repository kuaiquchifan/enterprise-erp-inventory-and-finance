from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, DateTime, ForeignKey

# 登录日志模型，记录用户的登录行为，包括成功与失败的登录尝试
class LoginLog(Base):
    __tablename__ = 'login_log'
    id = Column(Integer, primary_key=True, autoincrement=True)
    user_id = Column(Integer, ForeignKey('user.id'))
    account = Column(String(255))
    result = Column(String(50))  # success / failed
    failure_reason = Column(String(255))
    ip_address = Column(String(50))
    user_agent = Column(String(255))
    device_name = Column(String(255))
    created_at = Column(DateTime)
    updated_at = Column(DateTime)