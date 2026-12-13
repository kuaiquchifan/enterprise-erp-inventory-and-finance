from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, ForeignKey, Numeric, DateTime

# 财务账户和会计科目表。
class Account(Base):
    __tablename__ = 'account'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    parent_id = Column(Integer, ForeignKey('account.id'))
    code = Column(String(50))
    name = Column(String(255))
    type = Column(String(50))               # asset / liability / income / expense / cash / bank
    direction = Column(String(50))          # debit / credit
    bank_name = Column(String(255))
    bank_account_no = Column(String(255))
    opening_balance = Column(Numeric(18, 2))
    is_active = Column(Boolean)
    created_at = Column(DateTime)
    updated_at = Column(DateTime)