from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, ForeignKey, Numeric, DateTime, JSON

class MasterData(Base):
    __tablename__ = 'master_data'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    group_code = Column(String(50))
    parent_id = Column(Integer, ForeignKey('master_data.id'))
    code = Column(String(50))
    name = Column(String(255))
    value = Column(String(255))
    sort_order = Column(Integer)
    extra = Column(JSON)              # JSON
    is_active = Column(Boolean, default=True) # 启用状态；通常停用而不是物理删除