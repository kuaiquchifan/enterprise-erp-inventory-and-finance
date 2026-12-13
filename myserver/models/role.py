from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey

class Role(Base):
    __tablename__ = 'role'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    name = Column(String(255), nullable=False)
    code = Column(String(255), nullable=False, unique=True) # 角色编码字段。
    is_system = Column(Boolean, default=False)
    is_active = Column(Boolean, default=True)
    description = Column(String(255))
    created_at = Column(DateTime)