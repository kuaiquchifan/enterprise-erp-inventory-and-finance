from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey

class User(Base):
    __tablename__ = 'user'
    id = Column(Integer, primary_key=True, autoincrement=True)
    organization_id = Column(Integer, ForeignKey('organization.id'))
    department_id = Column(Integer, ForeignKey('department.id'))
    username = Column(String(255), nullable=False, unique=True)
    name = Column(String(255), nullable=False)
    phone = Column(String(50))
    email = Column(String(255), unique=True)
    password = Column(String(255))
    avatar_url = Column(String(255))
    position = Column(String(255))
    status = Column(String(50))  # active / disabled / locked
    last_login_at = Column(DateTime)
    created_at = Column(DateTime)