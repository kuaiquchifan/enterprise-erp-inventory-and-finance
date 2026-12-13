from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, ForeignKey, Numeric, DateTime

# 财务凭证头表。
class FinanceEntry(Base):
    __tablename__ = 'finance_entry'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    entry_no = Column(String(50), nullable=False, unique=True)
    entry_type = Column(String(50))         # journal / receipt / payment / expense / transfer
    entry_date = Column(DateTime)
    partner_id = Column(Integer, ForeignKey('partner.id'))
    related_document_id = Column(Integer, ForeignKey('business_document.id'))
    department_id = Column(Integer, ForeignKey('department.id'))
    description = Column(String(255))
    status = Column(String(50))
    approval_status = Column(String(50))
    created_by = Column(Integer, ForeignKey('user.id'))
    approved_by = Column(Integer, ForeignKey('user.id'))
    created_at = Column(DateTime)
    posted_at = Column(DateTime)
    updated_at = Column(DateTime)