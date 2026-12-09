"""Password to bcrypt hash helper.

Usage:
  python hashpassword.py --password <your-password>
  python hashpassword.py

Requires: pip install bcrypt
"""

import argparse
import sys

try:
    import bcrypt
except ImportError:
    print("bcrypt package not installed. Install via: pip install bcrypt")
    sys.exit(1)


def hash_password(password: str, rounds: int = 12) -> str:
    """Hash a plain-text password using bcrypt."""
    if not isinstance(password, (str, bytes)) or password == "":
        raise ValueError("Password must be a non-empty string")

    pwd_bytes = password.encode("utf-8") if isinstance(password, str) else password
    salt = bcrypt.gensalt(rounds=rounds)
    hashed = bcrypt.hashpw(pwd_bytes, salt)
    return hashed.decode("utf-8")


def verify_password(password: str, hashed: str) -> bool:
    """Verify plain password against existing hash."""
    pwd_bytes = password.encode("utf-8")
    hashed_bytes = hashed.encode("utf-8")
    return bcrypt.checkpw(pwd_bytes, hashed_bytes)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Generate/check bcrypt password hashes")
    parser.add_argument("--password", "-p", type=str, help="Plaintext password to hash")
    parser.add_argument("--hash", "-H", type=str, help="Existing hash to verify against")
    parser.add_argument("--rounds", "-r", type=int, default=12, help="bcrypt rounds (cost factor)")

    args = parser.parse_args()

    if args.password:
        hashed = hash_password(args.password, rounds=args.rounds)
        print(f"Plain: {args.password}")
        print(f"Hash : {hashed}")

        if args.hash:
            result = verify_password(args.password, args.hash)
            print(f"Verify against provided hash: {result}")
    else:
        try:
            while True:
                pwd = input("Enter password (blank to exit): ").strip()
                if pwd == "":
                    print("Bye")
                    break
                hashed = hash_password(pwd, rounds=args.rounds)
                print(f"Hash: {hashed}")

                verify = verify_password(pwd, hashed)
                print(f"Verify: {verify}\n")
        except KeyboardInterrupt:
            print("\nInterrupted. Bye")
            sys.exit(0)
