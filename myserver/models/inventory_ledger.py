from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey, Numeric

# 库存流水表
class InventoryLedger(Base):
    __tablename__ = 'inventory_ledger'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    product_id = Column(Integer, ForeignKey('product.id'))
    warehouse_id = Column(Integer, ForeignKey('warehouse.id'))
    document_id = Column(Integer, ForeignKey('business_document.id'))
    document_line_id = Column(Integer, ForeignKey('business_document_detail.id'))
    movement_type = Column(String(50))      # in / out / transfer / adjustment
    quantity = Column(Numeric(18, 2))           # 入库为正，出库为负
    unit_cost = Column(Numeric(18, 2))
    amount = Column(Numeric(18, 2))
    batch_no = Column(String(255))
    serial_no = Column(String(255))
    expiry_date = Column(DateTime)
    occurred_at = Column(DateTime)
    created_by = Column(Integer, ForeignKey('user.id'))