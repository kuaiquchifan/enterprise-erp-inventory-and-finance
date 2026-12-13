from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey, Numeric

# 业务单据明细。
class BusinessDocumentDetail(Base):
    __tablename__ = 'business_document_detail'
    id = Column(Integer, primary_key=True, autoincrement=True)
    document_id = Column(Integer, ForeignKey('business_document.id'))
    line_no = Column(Integer)
    product_id = Column(Integer, ForeignKey('product.id'))
    description = Column(String(255))
    quantity = Column(Numeric(18, 2))
    actual_quantity = Column(Numeric(18, 2))
    unit_id = Column(Integer, ForeignKey('master_data.id'))  # master_data
    unit_price = Column(Numeric(18, 2))
    discount_amount = Column(Numeric(18, 2))
    tax_rate = Column(Numeric(5, 2))
    amount = Column(Numeric(18, 2))
    batch_no = Column(String(255))
    serial_no = Column(String(255))
    warehouse_id = Column(Integer, ForeignKey('warehouse.id'))
    remark = Column(String(255))