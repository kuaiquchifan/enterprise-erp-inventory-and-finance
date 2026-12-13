from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey
from myserver.core.db import Base

class Organization(Base):
    __tablename__ = 'organization'
    id = Column(Integer, primary_key=True, autoincrement=True)
    parent_id = Column(Integer, ForeignKey('organization.id'))  # 上级组织，支持树形结构
    name = Column(String(255), nullable=False)
    code = Column(String(255), nullable=False, unique=True)
    type = Column(String(50))  # company / department
    is_active = Column(Boolean, default=True)
    created_at = Column(DateTime)
    updated_at = Column(DateTime)