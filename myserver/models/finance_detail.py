from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, ForeignKey, Numeric, DateTime

# 财务凭证明细表。
class FinanceDetail(Base):
    __tablename__ = 'finance_detail'
    id = Column(Integer, primary_key=True, autoincrement=True)
    entry_id = Column(Integer, ForeignKey('finance_entry.id'))
    line_no = Column(Integer)
    account_id = Column(Integer, ForeignKey('account.id'))
    debit = Column(Numeric(18, 2))
    credit = Column(Numeric(18, 2))
    description = Column(String(255))
    document_id = Column(Integer, ForeignKey('business_document.id'))
    settled_amount = Column(Numeric(18, 2))
    created_at = Column(DateTime)
    updated_at = Column(DateTime)