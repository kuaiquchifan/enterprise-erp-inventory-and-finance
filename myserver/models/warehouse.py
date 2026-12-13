from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey

# 仓库模型，表示系统中的仓库、库区、库位等信息
class Warehouse(Base):
    __tablename__ = 'warehouse'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    parent_id = Column(Integer, ForeignKey('warehouse.id'))
    code = Column(String(255), nullable=False, unique=True)
    name = Column(String(255), nullable=False)
    type = Column(String(50))  # warehouse / area / location
    address = Column(String(255))
    manager_id = Column(Integer, ForeignKey('user.id'))
    is_active = Column(Boolean, default=True) # 仓库启用状态；通常停用而不是物理删除
    created_at = Column(DateTime) # 创建时间
    updated_at = Column(DateTime) # 更新时间