from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey, Numeric

# 业务单据表头。
class BusinessDocument(Base):
    __tablename__ = 'business_document'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    document_no = Column(String(255), nullable=False, unique=True)
    document_type = Column(String(50))
    business_date = Column(DateTime)
    due_date = Column(DateTime)
    partner_id = Column(Integer, ForeignKey('partner.id'))
    warehouse_from_id = Column(Integer, ForeignKey('warehouse.id'))
    warehouse_to_id = Column(Integer, ForeignKey('warehouse.id'))
    related_document_id = Column(Integer, ForeignKey('business_document.id'))
    department_id = Column(Integer, ForeignKey('department.id'))
    created_by = Column(Integer, ForeignKey('user.id'))
    approved_by = Column(Integer, ForeignKey('user.id'))
    status = Column(String(50))
    approval_status = Column(String(50))
    total_amount = Column(Numeric(18, 2))
    discount_amount = Column(Numeric(18, 2))
    tax_amount = Column(Numeric(18, 2))
    paid_amount = Column(Numeric(18, 2))
    currency = Column(String(50))
    remark = Column(String(255))
    extra = Column(String)  # JSON：流程特有字段
    created_at = Column(DateTime)
    updated_at = Column(DateTime)