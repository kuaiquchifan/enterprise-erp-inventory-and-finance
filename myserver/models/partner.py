from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey, Numeric

# 合作伙伴模型，表示系统中的客户、供应商等合作伙伴信息
class Partner(Base):
    __tablename__ = 'partner'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    code = Column(String(255), nullable=False, unique=True)
    name = Column(String(255), nullable=False)
    type = Column(String(50))  # customer / supplier / both
    contact_name = Column(String(255))
    phone = Column(String(50))
    email = Column(String(255))
    address = Column(String(255))
    tax_number = Column(String(255))
    bank_account = Column(String(255))
    credit_limit = Column(Numeric(18, 2))
    contacts = Column(String(255))  # JSON：其他联系人列表
    is_active = Column(Boolean, default=True) # 合作伙伴启用状态；通常停用而不是物理删除
    created_at = Column(DateTime) # 创建时间
    updated_at = Column(DateTime) # 更新时间